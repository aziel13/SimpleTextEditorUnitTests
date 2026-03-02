using SimpleTextEditor.Utilities;

namespace SimpleTextEditorUnitTests;

[TestFixture]
public class FileWriterTest
{
    [Test]
    public void TestFileExists()
    {
        
        string fileName = "SampleData.txt";

        bool expected = true;
        
        FileWriter fileWriter = new FileWriter();
        bool actual = fileWriter.FileExists(fileName);
        
        Assert.That(actual, Is.EqualTo(expected));

    }
    
    [Test]
    public void TestWriteStringToFile()
    {
        
        string fileName = "WriteData.txt";
        string expected = "Hello World";
        
        FileWriter fileWriter = new FileWriter();
        fileWriter.WriteDataToFile(fileName, expected);
        
        string actual = File.ReadAllText(fileName);
        
        Assert.That(actual, Is.EqualTo(expected));

    }
    
    [Test]
    public void TestWriteArrayOfStringsToFile()
    {
        
        string fileName = "WriteData.txt";
        string expected = "Hello World";
        
        FileWriter fileWriter = new FileWriter();
        fileWriter.WriteDataToFile(fileName, expected);
        
        string actual = File.ReadAllText(fileName);
        
        Assert.That(actual, Is.EqualTo(expected));

    }
    
    [Test]
    public void TestWriteStream()
    {
        
        string fileName = "WriteData.txt";
        string input = "Hello World";
        string expected = $"{input}\r\n" ;
        FileWriter fileWriter = new FileWriter();
        
        try
        {
            using StreamWriter writer = fileWriter.OpenWriteStream(fileName);
            writer.WriteLine( input);
        }
        catch (IOException ex)
        {
            Console.WriteLine($"An error occurred: {ex.Message}");
        }
        
        string actual = File.ReadAllText(fileName);

        
        Assert.That(actual, Is.EqualTo(expected));

    }
}