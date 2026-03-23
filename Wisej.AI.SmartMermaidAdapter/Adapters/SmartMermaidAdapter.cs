///////////////////////////////////////////////////////////////////////////////
//
// (C) 2024 ICE TEA GROUP LLC - ALL RIGHTS RESERVED
//
// 
//
// ALL INFORMATION CONTAINED HEREIN IS, AND REMAINS
// THE PROPERTY OF ICE TEA GROUP LLC AND ITS SUPPLIERS, IF ANY.
// THE INTELLECTUAL PROPERTY AND TECHNICAL CONCEPTS CONTAINED
// HEREIN ARE PROPRIETARY TO ICE TEA GROUP LLC AND ITS SUPPLIERS
// AND MAY BE COVERED BY U.S. AND FOREIGN PATENTS, PATENT IN PROCESS, AND
// ARE PROTECTED BY TRADE SECRET OR COPYRIGHT LAW.
//
// DISSEMINATION OF THIS INFORMATION OR REPRODUCTION OF THIS MATERIAL
// IS STRICTLY FORBIDDEN UNLESS PRIOR WRITTEN PERMISSION IS OBTAINED
// FROM ICE TEA GROUP LLC.
//
///////////////////////////////////////////////////////////////////////////////

using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Threading.Tasks;
using Wisej.Web;
using Wisej.Web.Ext.Mermaid;
using static Wisej.AI.SmartSession;

namespace Wisej.AI.Adapters
{
	/// <summary>
	/// Provides an adapter that enhances a <see cref="Mermaid"/> control with AI-driven features,  such as automatic
	/// diagram generation and validation.
	/// </summary>
	/// <remarks>This adapter integrates AI capabilities to assist in creating and validating diagrams within a 
	/// <see cref="Mermaid"/> control. It supports automatic retries for fixing invalid diagrams,  configurable through the
	/// <see cref="MaxIterations"/> property. The adapter is designed to  streamline the process of working with dynamic
	/// diagrams in applications.</remarks>
	[ApiCategory("SmartAdapter")]
	[Extends(typeof(Mermaid), allowMultiple: false)]
	[Description("Enhances a Mermaid control with several AI features.")]
	public class SmartMermaidAdapter : SmartAdapter
	{
		private SmartPrompt _prompt;

		/// <summary>
		/// Initializes a new instance of the <see cref="SmartMermaidAdapter"/> class.
		/// </summary>
		public SmartMermaidAdapter() : this(null)
		{
			_prompt = new SmartPrompt("[SmartMermaidAdapter.Prompt]");
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="SmartMermaidAdapter"/> class with the specified container.
		/// </summary>
		/// <param name="container">An <see cref="IContainer"/> that represents the container of the component.</param>
		public SmartMermaidAdapter(IContainer container)
			: base(container)
		{
			_prompt = new SmartPrompt("[SmartMermaidAdapter.Prompt]");
		}

		#region Events

		/// <summary>
		/// Occurs when the model generates an invalid diagram.
		/// </summary>
		/// <remarks>Subscribe to this event to handle errors that may occur. The event provides an  <see
		/// cref="ErrorEventArgs"/> instance containing details about the error.</remarks>
		public event ErrorEventHandler Error;

		/// <summary>
		/// Raises the <see cref="Error"/> event with the specified event data.
		/// </summary>
		/// <param name="e">The <see cref="ErrorEventArgs"/> instance containing the event data. Cannot be <see langword="null"/>.</param>
		protected virtual void OnError(ErrorEventArgs e)
		{
			this.Error?.Invoke(this, e);
		}

		#endregion

		#region Properties

		/// <summary>
		/// Gets or sets the maximum number of times the adapter will
		/// try to fix the diagram if the validation fails.
		/// </summary>
		/// <remarks>
		/// This is useful to avoid infinite loops in case the AI keeps generating invalid diagrams.</remarks>

		[DefaultValue(3)]
		[Description("The maximum number of times the adapter will try to fix the diagram if the validation fails.")]
		public int MaxIterations
		{
			get;
			set;
		} = 3;

		#endregion

		#region Implementation

		/// <inheritdoc/>
		protected override void OnControlCreated(Control control)
		{
			control.TextChanged += Control_TextChanged;
		}

		/// <inheritdoc/>
		protected override void OnControlDisposed(Control control)
		{
			control.TextChanged -= Control_TextChanged;
		}

		private void Control_TextChanged(object sender, System.EventArgs e)
		{
			if (this.AutoRun)
				RunAsync((Control)sender);
		}

		protected async override Task<Message> RunAsyncCore(Control control, object state)
		{
			if (control == null)
				throw new ArgumentNullException(nameof(control));

			if (control is Mermaid mermaid)
			{
				var text = mermaid.Text;

				if (!String.IsNullOrEmpty(text))
				{
					var session = CreateSession(_prompt);
					return await GenerateDiagram(mermaid, text, session);
				}
			}

			return null;
		}

		private async Task<Message> GenerateDiagram(Mermaid mermaid, string text, SmartSession session)
		{
			Debug.Assert(text != "");
			Debug.Assert(text != null);
			Debug.Assert(mermaid != null);
			Debug.Assert(session != null);

			Message response = new Message();
			ValidationResult validation = null;
			mermaid.ShowLoader = true;

			for (int i = 0, m = this.MaxIterations; i < m; i++)
			{

				response = await session.AskAsync(text);

				// validate the diagram.
				validation = await mermaid.ValidateAsync(response.Text);
				if (validation.Valid)
				{
					mermaid.Diagram = response.Text;
					mermaid.ShowLoader = false;
					return response;
				}
			}

			// if we are here, validation failed.
			OnError(new ErrorEventArgs(mermaid, validation.Message));
			mermaid.ShowLoader = false;

			return response;
		}

		#endregion

		#region ParseValueEventHandler

		/// <summary>
		/// Represents the method that will handle the <see cref="SmartMermaidAdapter.Error"/> event.
		/// </summary>
		/// <param name="sender">The source of the event.</param>
		/// <param name="e">An <see cref="ErrorEventArgs"/> that contains the event data.</param>
		public delegate void ErrorEventHandler(object sender, ErrorEventArgs e);

		/// <summary>
		/// Provides data for an error event raised by a <see cref="Mermaid"/> control.
		/// </summary>
		public class ErrorEventArgs : EventArgs
		{
			/// <summary>
			/// Provides data for an error event raised by a <see cref="Mermaid"/> control.
			/// </summary>
			/// <param name="control">The <see cref="Mermaid"/> control related to the error event.</param>
			/// <param name="error">A string describing the error that occurred.</param>
			public ErrorEventArgs(Mermaid control, string error)
			{
				this.Error = error;
				this.Control = control;
			}

			/// <summary>
			/// Gets the <see cref="Mermaid"/> instance related to the error event.
			/// </summary>
			public Mermaid Control
			{
				get;
			}

			/// <summary>
			/// Gets the error message.
			/// </summary>
			public string Error
			{
				get;
			}
		}

		#endregion

	}
}
