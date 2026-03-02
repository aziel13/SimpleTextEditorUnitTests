using System.Text;
using SimpleTextEditor.Utilities;

using NSubstitute;
using NUnit.Framework;

namespace SimpleTextEditorUnitTests;

[TestFixture]
public class FileManagerTest
{
    [Test]
    public void TestReadFile()
    {
        var fileReaderMock = Substitute.For<IFileReader>();
        var fileManager = new FileManager(fileReaderMock,null);
        var fileName = "testFile.txt";
        var fileContent = "Test File Content";
        var expectedOutput = "Test File Content";
   
        
        fileReaderMock.FileExists(fileName).Returns(true);
        fileReaderMock.ReadDataFromFile(fileName).Returns(fileContent);
        
        var result = fileManager.ReadDataFromFile(fileName);

        Assert.That(expectedOutput, Is.EqualTo(result));
        
        fileReaderMock.Received().FileExists(fileName);
        fileReaderMock.Received().ReadDataFromFile(fileName);
    }
    
    [Test]
    public void TestReadFileStream()
    {
        var fileReaderMock = Substitute.For<IFileReader>();
        var fileManager = new FileManager(fileReaderMock,null);
        var fileName = "testFile.txt";
        var fileContent = "Test File Content";
        var expectedOutput = "Test File Content";
             
        var stream = new MemoryStream(Encoding.UTF8.GetBytes(expectedOutput)); 
        fileReaderMock.OpenReadStream(fileName).Returns(stream);
 
        var result = fileManager.OpenReadStream(fileName);

        Assert.That(stream, Is.EqualTo(result));
        
        fileReaderMock.Received().OpenReadStream(fileName);
    }

    [Test]
    public void TestWriteStringToFile()
    {
        
        var fileWriterMock = Substitute.For<IFileWriter>();
        var fileManager = new FileManager(null,fileWriterMock);
        string fileName = "SampleData.txt";
        string input = "Hello World";
        
        fileWriterMock.FileExists(Arg.Any<string>()).Returns(false);
        fileManager.WriteDataToFile(fileName,input);

        fileWriterMock.Received(1).WriteDataToFile(fileName, input);
    }

    [Test]
    public void TestWriteArrayOfStringsToFile()
    {
        
        var fileWriterMock = Substitute.For<IFileWriter>();
        var fileManager = new FileManager(null,fileWriterMock);
        string fileName = "SampleData.txt";
        string[] input = ["Hello World","Hello World2"];
        
        fileWriterMock.FileExists(Arg.Any<string>()).Returns(false);
        fileManager.WriteDataToFile(fileName,input);

        fileWriterMock.Received(1).WriteDataToFile(fileName, input);
    }

    [Test]
    public void TestStreamWriteToFile()
    {
        
        var fileWriterMock = Substitute.For<IFileWriter>();
        var fileManager = new FileManager(null,fileWriterMock);
        string fileName = "SampleData.txt";
        string input = "Hello World";
        
        fileWriterMock.FileExists(Arg.Any<string>()).Returns(false);
        fileManager.StreamWriteDataToFile(fileName,input);

        fileWriterMock.Received(1).StreamWriteDataToFile(fileName, input);
    }
    
}