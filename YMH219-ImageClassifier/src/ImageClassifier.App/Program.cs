namespace ImageClassifier.App;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        var form = new MainForm();
        var args = Environment.GetCommandLineArgs();
        if (args.Length >= 5 && args[1] == "--screenshots")
            form.Shown += async (_, _) => await form.CaptureDocumentationScreenshotsAsync(args[2], args[3], args[4]);

        Application.Run(form);
    }
}
