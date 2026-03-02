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
        var fileManager = new FileManager(fileReaderMock);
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

}