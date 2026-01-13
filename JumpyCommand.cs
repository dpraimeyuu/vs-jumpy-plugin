using Microsoft.VisualStudio.Shell;
using Microsoft.VisualStudio.Text.Editor;
using System;
using System.ComponentModel.Design;
using Task = System.Threading.Tasks.Task;

namespace VSJumpyPlugin
{
    /// <summary>
    /// Command handler for activating Jumpy mode.
    /// </summary>
    internal sealed class JumpyCommand
    {
        public const int CommandId = 0x0100;
        public static readonly Guid CommandSet = new Guid("a1b2c3d4-5678-90ab-cdef-123456789abc");

        private readonly AsyncPackage _package;

        private JumpyCommand(AsyncPackage package, OleMenuCommandService commandService)
        {
            _package = package ?? throw new ArgumentNullException(nameof(package));
            commandService = commandService ?? throw new ArgumentNullException(nameof(commandService));

            var menuCommandID = new CommandID(CommandSet, CommandId);
            var menuItem = new MenuCommand(Execute, menuCommandID);
            commandService.AddCommand(menuItem);
        }

        public static JumpyCommand Instance { get; private set; }

        private Microsoft.VisualStudio.Shell.IAsyncServiceProvider ServiceProvider => _package;

        public static async Task InitializeAsync(AsyncPackage package)
        {
            await ThreadHelper.JoinableTaskFactory.SwitchToMainThreadAsync(package.DisposalToken);

            OleMenuCommandService commandService = await package.GetServiceAsync(typeof(IMenuCommandService)) as OleMenuCommandService;
            Instance = new JumpyCommand(package, commandService);
        }

        private void Execute(object sender, EventArgs e)
        {
            ThreadHelper.ThrowIfNotOnUIThread();

            try
            {
                var textView = GetActiveTextView();
                if (textView != null)
                {
                    JumpyModeHandler.Instance.Activate(textView);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error executing Jumpy command: {ex}");
            }
        }

        private IWpfTextView GetActiveTextView()
        {
            ThreadHelper.ThrowIfNotOnUIThread();

            try
            {
                var textManager = ServiceProvider.GetServiceAsync(typeof(Microsoft.VisualStudio.TextManager.Interop.SVsTextManager)).Result
                    as Microsoft.VisualStudio.TextManager.Interop.IVsTextManager;

                if (textManager == null)
                {
                    return null;
                }

                Microsoft.VisualStudio.TextManager.Interop.IVsTextView textViewCurrent;
                int result = textManager.GetActiveView(1, null, out textViewCurrent);

                if (result != Microsoft.VisualStudio.VSConstants.S_OK || textViewCurrent == null)
                {
                    return null;
                }

                var componentModel = ServiceProvider.GetServiceAsync(typeof(Microsoft.VisualStudio.ComponentModelHost.SComponentModel)).Result
                    as Microsoft.VisualStudio.ComponentModelHost.IComponentModel;

                if (componentModel == null)
                {
                    return null;
                }

                var editorAdapterFactoryService = componentModel.GetService<Microsoft.VisualStudio.Editor.IVsEditorAdaptersFactoryService>();
                return editorAdapterFactoryService?.GetWpfTextView(textViewCurrent);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error getting active text view: {ex}");
                return null;
            }
        }
    }
}
