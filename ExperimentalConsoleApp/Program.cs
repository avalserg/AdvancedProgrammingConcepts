using System.Text.Json;

var s = "{ \"props\": \"Hello\"}".ConvertTo<MyClass>();

Console.WriteLine(s?.Prop ?? "");
var reflection = typeof(MyClass).Assembly.GetTypes();

foreach (var VARIABLE in reflection)
{
    Console.WriteLine(VARIABLE.Name);
}
Action<string> pipe = (msg) => Try(msg, (msg1) => Wrap(msg1, (msg2) => Wrap1(msg2, First)));
pipe("1");
//Try3("args", (msg) => Try2(msg, (msg2) => Try(msg2, (msg3) => Wrap(msg3, First))));
void First(string msg)
{
    Console.WriteLine($"executing {msg} {nameof(First)} function");
}
void Second(string msg)
{
    Console.WriteLine($"executing {msg} {nameof(Second)} function");
}
void Wrap(string msg, Action<string> function)
{
    Console.WriteLine($"start executing {nameof(Wrap)} function");
    function(msg);
    Console.WriteLine($"stop executing {nameof(Wrap)} function");
}
void Wrap1(string msg, Action<string> function)
{
    Console.WriteLine($"start executing {nameof(Wrap1)} function");
    function(msg);
    Console.WriteLine($"stop executing {nameof(Wrap1)} function");
}
void Wrap2(string msg, Action<string> function)
{
    Console.WriteLine($"start executing {nameof(Wrap2)} function");
    function(msg);
    Console.WriteLine($"stop executing {nameof(Wrap2)} function");
}
void Try(string msg, Action<string> function)
{
    try
    {
        Console.WriteLine($"start executing {nameof(Try)} function");
        function(msg);
    }
    catch (Exception)
    {

    }
}
class MyClass
{
    public string Prop { get; set; }
}

static class Convert
{
    public static T? ConvertTo<T>(this string str)
    {
        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        var obj = JsonSerializer.Deserialize<T>(str, options);
        return obj;
    }
}