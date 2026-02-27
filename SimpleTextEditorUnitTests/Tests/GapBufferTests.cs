using System.Diagnostics;
using SimpleTextEditor.Utilities;

namespace SimpleTextEditorUnitTests;

[TestFixture]
public class GapBufferTests
{
    
  [Test]
  public void TestGapBufferInit()
  {
    int capacity = 1024;
    
    GapBuffer<string> gapBuffer = new GapBuffer<string>(capacity);       
    
    Assert.That(gapBuffer.Capacity, Is.EqualTo(capacity));
    Assert.That(gapBuffer.Buffer, Is.InstanceOf<string[]>() );
    Assert.That(gapBuffer.GapStart, Is.EqualTo(0));
    Assert.That(gapBuffer.GapEnd, Is.EqualTo(gapBuffer.Capacity - 1));
    
  }
  
  [Test]
  public void TestGapBufferInsert()
  {
    int capacity = 1024;
    string input = "word";
    GapBuffer<string> gapBuffer = new GapBuffer<string>(capacity);

    int gapStart = gapBuffer.GapStart;
    
    gapBuffer.Insert(input);


    Assert.That(gapBuffer.GapStart, Is.EqualTo(gapStart+1));
    
    Assert.That(gapBuffer.Buffer[gapBuffer.GapStart-1], Is.EqualTo(input)   );
    
  }

  [Test]
  public void TestGapBufferInsertIntoFullBuffer()
  {
    int capacity = 1;
    string input = "word";
    GapBuffer<string> gapBuffer = new GapBuffer<string>(capacity);

    
    gapBuffer.Insert(input);


    Assert.That(gapBuffer.GapStart, Is.LessThan(gapBuffer.Capacity));
  }


  [Test]
  public void TestEmptyBufferGapBufferGrowBuffer()
  {
    int capacity = 1024;

    GapBuffer<string> gapBuffer = new GapBuffer<string>(capacity);

    int expectedCapacity = capacity * 2;

    string[] bufferBeforeGrowthLeftSide = new string[gapBuffer.GapStart];
    string[] bufferBeforeGrowthRightSide = new string[capacity-gapBuffer.GapEnd];
    
    
    
    for (int i = 0; i < gapBuffer.Buffer.Length; i++)
    {
      if (i < gapBuffer.GapStart)
      {
        bufferBeforeGrowthLeftSide[i] = gapBuffer.Buffer[i];
      }
      else if(i >= gapBuffer.GapEnd)
      {
        bufferBeforeGrowthRightSide[i-gapBuffer.GapEnd] = gapBuffer.Buffer[i];
      }
    }
    
    gapBuffer.GrowBuffer();

    Assert.That(gapBuffer.Capacity, Is.EqualTo(expectedCapacity));
    Assert.That(gapBuffer.Buffer.Length, Is.EqualTo(expectedCapacity));
    
    Assert.That(bufferBeforeGrowthLeftSide, Is.SubsetOf(gapBuffer.Buffer)); 
    Assert.That(bufferBeforeGrowthRightSide, Is.SubsetOf(gapBuffer.Buffer)); 

  }
  
  
  [Test]
  public void TestValuedBufferGapBufferGrowBuffer()
  {
    int capacity = 1024;

    GapBuffer<string> gapBuffer = new GapBuffer<string>(capacity);

    int expectedCapacity = capacity * 2;

    string[] bufferBeforeGrowthLeftSide = new string[gapBuffer.GapStart];
    string[] bufferBeforeGrowthRightSide = new string[capacity-gapBuffer.GapEnd];
    
    
    
    for (int i = 0; i < gapBuffer.Buffer.Length; i++)
    {
      if (i < gapBuffer.GapStart)
      {
        bufferBeforeGrowthLeftSide[i] = gapBuffer.Buffer[i];
      }
      else if(i >= gapBuffer.GapEnd)
      {
        bufferBeforeGrowthRightSide[i-gapBuffer.GapEnd] = gapBuffer.Buffer[i];
      }
    }
    
    gapBuffer.GrowBuffer();

    Assert.That(gapBuffer.Capacity, Is.EqualTo(expectedCapacity));
    Assert.That(gapBuffer.Buffer.Length, Is.EqualTo(expectedCapacity));
    
    Assert.That(bufferBeforeGrowthLeftSide, Is.SubsetOf(gapBuffer.Buffer)); 
    Assert.That(bufferBeforeGrowthRightSide, Is.SubsetOf(gapBuffer.Buffer)); 

  }

}