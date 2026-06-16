using System.Text;
using AutoClicker.Constants;
using AutoClicker.Infrastructure;
using AutoClicker.Models;
using AutoClicker.Services;
namespace AutoClicker;

class Program
{
    private const string DefaultConfigPath = "config.json";

    static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;

        string configPath;
        try
        {
            configPath = ParseConfigPath(args);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
            return;
        }

        AppConfig config;

        try
        {
            config = ConfigLoader.Load(configPath);
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine(string.Format(Messages.ConfigNotFound, configPath));
            ConfigLoader.CreateDefault(configPath);
            Console.WriteLine(string.Format(Messages.ConfigCreated, configPath));
            return;
        }
        catch (Exception ex)
        {
            Console.WriteLine(string.Format(Messages.ConfigError, ex.Message));
            return;
        }

        try
        {
            var input = new NativeInput();
            var engine = new ClickerEngine(config, input, input, Console.WriteLine);

            Console.CancelKeyPress += (_, e) =>
            {
                e.Cancel = true;
                engine.Stop();
            };

            engine.Run();
        }
        catch (Exception ex)
        {
            Console.WriteLine(string.Format(Messages.FatalError, ex.Message));
        }
    }

    private static string ParseConfigPath(string[] args)
    {
        if (args.Length == 0)
            return DefaultConfigPath;

        if (args.Length == 2 && args[0] == "--config")
            return args[1];

        if (args.Length == 1 && args[0] == "--config")
            throw new ArgumentException(Messages.MissingConfigPath);

        throw new ArgumentException(string.Format(Messages.UnknownArgument, args[0]));
    }
}
