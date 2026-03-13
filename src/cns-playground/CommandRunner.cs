using System.CommandLine;

namespace cns_playground;

public class CommandRunner
{
    public static int InvokeRoot(Command[] commands, string[] args)
    {
        var root = new RootCommand();

        foreach (var command in commands)
        {
            root.Add(command);
        }

        return root.Parse(args).Invoke();
    }
}