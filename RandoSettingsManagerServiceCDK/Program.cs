using Amazon.CDK;

namespace RandoSettingsManagerServiceCDK;

sealed class Program
{
    public static void Main()
    {
        App app = new();
        // Environment-agnostic: the account and region are resolved from the credentials
        // at diff/deploy time, so synthesis needs no AWS access.
        new RandoSettingsManagerStack(app, "RandoSettingsManager", new StackProps());
        app.Synth();
    }
}