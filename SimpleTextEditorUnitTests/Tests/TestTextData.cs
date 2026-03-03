using SimpleTextEditor;

namespace SimpleTextEditorUnitTests;

[TestFixture]
public class TestTextData
{

    [Test]
    public void TestGapBufferInitialized()
    {
        
        int capacity = 1024;
    
        TextData fileData = new TextData(capacity);
         
        Assert.That(fileData.GapBuffer.Capacity, Is.EqualTo(capacity));
        Assert.That(fileData.GapBuffer, Is.InstanceOf<char[]>() );
        Assert.That(fileData.GapBuffer.GapStart, Is.EqualTo(0));
        Assert.That(fileData.GapBuffer.GapEnd, Is.EqualTo(fileData.GapBuffer.Capacity - 1));
        
    }
    
    
}