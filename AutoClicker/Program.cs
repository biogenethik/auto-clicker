using AutoClicker.Constants;
using AutoClicker.Infrastructure;
using AutoClicker.Models;
using AutoClicker.Services;
using System.Text;
namespace AutoClicker;

class Program
{
    private const string DefaultConfigPath = "config.json";

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        AppConfigModel config;

        try
        {
            config = ConfigService.Load(DefaultConfigPath);
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine(string.Format(Messages.ConfigNotFound, DefaultConfigPath));
            ConfigService.CreateDefault(DefaultConfigPath);
            Console.WriteLine(string.Format(Messages.ConfigCreated, DefaultConfigPath));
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
            var engine = new ClickerService(config, input, input, Console.WriteLine);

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
}