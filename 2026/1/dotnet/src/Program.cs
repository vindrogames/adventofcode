using System.Runtime.CompilerServices;

Console.WriteLine("Starting AOC - 2026/1/1");
bool TEST = true;

string file = "";
if (TEST)
{
    file = "test.txt";
}
else
{
    file = "input.txt";
}

Dictionary<string, int> parts = new Dictionary<string, int>();

try
{
    // open the file using a stream reader
    StreamReader reader = new StreamReader(file);

    string line;
    while ( (line = reader.ReadLine()) != null )
    {
        //Console.WriteLine(line);
        int value=0;
        if (parts.TryGetValue(line, out value))
        {
            value = value + 1;
            parts[line] = value;
        }
        else
        {
            parts.Add(line,0);
        }
    }
    reader.Close();

    
}
catch (IOException e)
{
    Console.WriteLine("Cannot read file");
    Console.WriteLine(e.Message);
}

foreach ( KeyValuePair<string, int> kvp in parts)
{
    Console.WriteLine("Key = {0}, Value = {1}", kvp.Key, kvp.Value);
}