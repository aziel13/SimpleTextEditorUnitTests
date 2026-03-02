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
    
    GapBuffer gapBuffer = new GapBuffer(capacity);       
    
    Assert.That(gapBuffer.Capacity, Is.EqualTo(capacity));
    Assert.That(gapBuffer.Buffer, Is.InstanceOf<char[]>() );
    Assert.That(gapBuffer.GapStart, Is.EqualTo(0));
    Assert.That(gapBuffer.GapEnd, Is.EqualTo(gapBuffer.Capacity - 1));
    
  }
  
  [Test]
  public void TestGapBufferInsert()
  {
    int capacity = 1024;
    char input = 'c';
    GapBuffer gapBuffer = new GapBuffer(capacity);

    int gapStart = gapBuffer.GapStart;
    
    gapBuffer.Insert(input);
    
    Assert.That(gapBuffer.GapStart, Is.EqualTo(gapStart+1));
    
    Assert.That(gapBuffer.Buffer[gapBuffer.GapStart-1], Is.EqualTo(input)   );
    
  }

  [Test]
  public void TestGapBufferStringInsert()
  {
    int capacity = 1024;
    string input = "word";
    GapBuffer gapBuffer = new GapBuffer(capacity);

    int gapStartBeforeInsert = gapBuffer.GapStart;
    
    gapBuffer.Insert(input);

    string actual = "";
    for (int i =gapStartBeforeInsert; i < gapBuffer.GapStart ; i++)
    {
      actual += gapBuffer.Buffer[i];
    }
    
    Assert.That(actual , Is.EqualTo(input)   );
  }
  
  [Test]
  public void TestGapBufferStringArrayInsert()
  {
    int capacity = 1024;
    string expectedInput = "";
    string[] input = ["a","string","array"];

    foreach (string s in input)
    {
      expectedInput += s;
    }

    GapBuffer gapBuffer = new GapBuffer(capacity);

    int gapStartBeforeInsert = gapBuffer.GapStart;
     
    gapBuffer.Insert(input);

    string actual = "";
    for (int i =gapStartBeforeInsert; i < gapBuffer.GapStart ; i++)
    {
      actual += gapBuffer.Buffer[i];
    }
    
    Assert.That(actual , Is.EqualTo(expectedInput)   );
  }
  
  [Test]
  public void TestGapBufferCharArrayInsert()
  {
    int capacity = 1024;
    
    string expectedOutput = "achararray";
    
    char[] input = ['a','c','h','a','r','a','r','r','a','y'];
    GapBuffer gapBuffer = new GapBuffer(capacity);

    int gapStartBeforeInsert = gapBuffer.GapStart;
    
    gapBuffer.Insert(input);

    string actual = "";
    for (int i =gapStartBeforeInsert; i < gapBuffer.GapStart ; i++)
    {
      actual += gapBuffer.Buffer[i];
    }
    
    Assert.That(actual , Is.EqualTo(expectedOutput)   );
  }

  [Test]
  public void TestGapBufferInsertIntoFullBuffer()
  {
    int capacity = 2;
    string input = "word";
    string input2 = "word2";
    GapBuffer gapBuffer = new GapBuffer(capacity);

    char[] inputCharArray = input.ToCharArray();
    
    int gapStartBeforeInsert1 = gapBuffer.GapStart;
    
    foreach (char c in inputCharArray)
    {

      gapBuffer.Insert(c);

    }
    
    inputCharArray = input2.ToCharArray();
    
    int gapStartBeforeInsert2 = gapBuffer.GapStart;
    
    foreach (char c in inputCharArray)
    {

      gapBuffer.Insert(c);

    }

    string actual1 = string.Empty;

    for (int i =gapStartBeforeInsert1; i< gapStartBeforeInsert2 ; i++)
    {
      actual1 += gapBuffer.Buffer[i];
    }


    string actual2 = string.Empty;
    for (int i =gapStartBeforeInsert2; i< gapBuffer.GapStart ; i++)
    {
      actual2 += gapBuffer.Buffer[i];
    }

    
    Assert.That(gapBuffer.GapStart, Is.LessThan(gapBuffer.Capacity));
    
    Assert.That(actual1, Is.EqualTo(input));

    Assert.That(actual2, Is.EqualTo(input2));
    
  }

  [Test]
  public void TestGapBufferRemoveFromLeft()
  {
    int capacity = 2;
    string input = "word";
    string expected = "wor";
    
    GapBuffer gapBuffer = new GapBuffer(capacity);
    
    int gapStartBeforeInsert1 = gapBuffer.GapStart;
    
    gapBuffer.Insert(input);

    gapBuffer.LeftHandRemove();
    
    string actual1 = string.Empty;
    
    for (int i =gapStartBeforeInsert1; i< gapBuffer.GapStart ; i++)
    {
      actual1 += gapBuffer.Buffer[i];
    }
    
    Assert.That(actual1, Is.EqualTo(expected));
 
  }

  [Test]
  public void TestGapBufferRemoveMultipleFromLeft()
  {
    int capacity = 2;
    string input = "word";
    string expected = "w";
    
    GapBuffer gapBuffer = new GapBuffer(capacity);
    
    int gapStartBeforeInsert1 = gapBuffer.GapStart;
    
    gapBuffer.Insert(input);

    gapBuffer.LeftHandRemove(3);
    
    string actual1 = string.Empty;
    
    for (int i =gapStartBeforeInsert1; i< gapBuffer.GapStart ; i++)
    {
      actual1 += gapBuffer.Buffer[i];
    }
    
    Assert.That(actual1, Is.EqualTo(expected));
 
  }
  [Test]
  public void TestGapBufferRemoveFromRight()
  {
    int capacity = 2;
    string input = "word";
    string expected = "wor";
    
    GapBuffer gapBuffer = new GapBuffer(capacity);
    
    gapBuffer.Insert(input);
    gapBuffer.MoveGap(2);
    
    gapBuffer.RightHandRemove();
    gapBuffer.MoveGap(3);

    string actual1 = string.Empty;
    
    for (int i =0; i< gapBuffer.GapStart ; i++)
    {
      actual1 += gapBuffer.Buffer[i];
    }
    
    Assert.That(actual1, Is.EqualTo(expected));
 
  }
  
  [Test]
  public void TestGapBufferRemoveMultipleFromRight()
  {
    int capacity = 2;
    string input = "word";
    string expected = "wo\0";
    
    GapBuffer gapBuffer = new GapBuffer(capacity);
    
    gapBuffer.Insert(input);
    gapBuffer.MoveGap(2);
    gapBuffer.RightHandRemove(2);

    string actual1 = string.Empty;
    
    for (int i =0; i< gapBuffer.GapStart ; i++)
    {
      actual1 += gapBuffer.Buffer[i];
    }
    for (int i =gapBuffer.GapEnd; i< gapBuffer.Capacity ; i++)
    {
      actual1 += gapBuffer.Buffer[i];
    }
    
    Assert.That(actual1, Is.EqualTo(expected));
 
  }

  
  [Test]
  public void TestEmptyBufferGapBufferGrowBuffer()
  {
    int capacity = 1024;

    GapBuffer gapBuffer = new GapBuffer(capacity);

    int expectedCapacity = capacity * 2;

    char[] bufferBeforeGrowthLeftSide = new char[gapBuffer.GapStart];
    char[] bufferBeforeGrowthRightSide = new char[capacity-gapBuffer.GapEnd];
    
    
    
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
    
    gapBuffer.GrowBuffer(1);

    Assert.That(gapBuffer.Capacity, Is.EqualTo(expectedCapacity));
    Assert.That(gapBuffer.Buffer.Length, Is.EqualTo(expectedCapacity));
    
    Assert.That(bufferBeforeGrowthLeftSide, Is.SubsetOf(gapBuffer.Buffer)); 
    Assert.That(bufferBeforeGrowthRightSide, Is.SubsetOf(gapBuffer.Buffer)); 

  }
  
  
  [Test]
  public void TestValuedBufferGapBufferGrowBuffer()
  {
    int capacity = 1024;

    GapBuffer gapBuffer = new GapBuffer(capacity);

    int expectedCapacity = capacity * 2;

    char[] bufferBeforeGrowthLeftSide = new char[gapBuffer.GapStart];
    char[] bufferBeforeGrowthRightSide = new char[capacity-gapBuffer.GapEnd];
    
    
    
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
    
    gapBuffer.GrowBuffer(1);

    Assert.That(gapBuffer.Capacity, Is.EqualTo(expectedCapacity));
    Assert.That(gapBuffer.Buffer.Length, Is.EqualTo(expectedCapacity));
    
    Assert.That(bufferBeforeGrowthLeftSide, Is.SubsetOf(gapBuffer.Buffer)); 
    Assert.That(bufferBeforeGrowthRightSide, Is.SubsetOf(gapBuffer.Buffer)); 

  }
 
  [Test]
  public void TestGapBufferMoveBufferLeft()
  {
    int capacity = 10;
    string input = "word"; 
    
    GapBuffer gapBuffer = new GapBuffer(capacity);
    
    gapBuffer.Insert(input);

    /*
     *start before 4
     * start after 1
     *
     * end before 9
     * end after 6
     */
    
    string expectedGapContents = string.Empty;

    for (int i = 1; i < 1 + gapBuffer.GapEnd-gapBuffer.GapStart; i++)
    {
      expectedGapContents +=  gapBuffer.Buffer[i];
    }

    int expectedGapStart = 1;
    int expectedGapEnd = capacity - (gapBuffer.GapStart);
    
    gapBuffer.MoveGap(1);
   
    string actualGapContents = string.Empty;

    for (int i = gapBuffer.GapStart; i < gapBuffer.GapEnd; i++)
    {
      actualGapContents +=  gapBuffer.Buffer[i];
    }
    

    Assert.That(gapBuffer.GapStart , Is.EqualTo(expectedGapStart) );
 
    Assert.That(gapBuffer.GapEnd , Is.EqualTo(expectedGapEnd) );

    Assert.That(actualGapContents , Is.EqualTo(expectedGapContents) );

  }
  
  [Test]
  public void TestGapBufferMoveBufferRight()
  {
    int capacity = 10;
    string input = "word"; 
    
    GapBuffer gapBuffer = new GapBuffer(capacity);
    
    gapBuffer.Insert(input);
    
    int expectedGapStart = 5;
    int expectedGapEnd = capacity -1;
    
    gapBuffer.MoveGap(5);
   
    string expectedGapContents = "word\0\0\0\0\0\0";
    
    string actualGapContents = string.Empty;

    for (int i = 0; i < gapBuffer.Capacity; i++)
    {
      actualGapContents +=  gapBuffer.Buffer[i];
    }
    

    Assert.That(gapBuffer.GapStart , Is.EqualTo(expectedGapStart) );
 
    Assert.That(gapBuffer.GapEnd , Is.EqualTo(expectedGapEnd) );

    Assert.That(actualGapContents , Is.EqualTo(expectedGapContents) );

  }

}