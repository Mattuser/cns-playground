using System.CommandLine;
using cns_playground;

var emailOption = new Option<string>("--email");
var ageOption = new Option<string>("--age");

var createUserCommand =
    new CommandBuilder("create-user")
        .AddOption(emailOption)
        .AddOption(ageOption)
        .SetAction(parseResult =>
        {
            var email = parseResult.GetValue(emailOption);
            var age = parseResult.GetValue(ageOption);

            Console.WriteLine($"User: {email} Age: {age}");
        })
        .Build();

CommandRunner.InvokeRoot([createUserCommand], args);