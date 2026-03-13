using SimpleTextEditor.Utilities;

namespace SimpleTextEditorUnitTests;

[TestFixture]
public class PieceTableTests
{
    //remove after complete. This is testing implementation, not behaviors.
    [Test]
    public void TestPieceTableInitNewFile()
    {
        string expectedOriginal = string.Empty;
        string expectedAdd = string.Empty;
        Piece[] expectedPieces = [new Piece(start:0,length:0,source:PieceEnum.ORIGINAL)];
        
        PieceTableDataStructure actual = new PieceTableDataStructure();
        
        Assert.That(actual.PieceTable.originalBuffer, Is.EqualTo(expectedOriginal));
        Assert.That(actual.PieceTable.addBuffer, Is.EqualTo(expectedAdd));
        Assert.That(actual.PieceTable.pieces.Count, Is.EqualTo(expectedPieces.Length));
        Assert.That(actual.PieceTable.pieces[0].ToString(), Is.EqualTo(expectedPieces[0].ToString()));

    }
    
    [Test]
    public void TestPieceTableGetTextNewDoc()
    {
        string expectedText = string.Empty;
        
        IPieceTable pieceTable = new PieceTableDataStructure();

        string actual = pieceTable.getText();
        
        Assert.That(actual, Is.EqualTo(expectedText));
        
    }
    
    [Test]
    public void TestPieceTableGetTextExistingDoc()
    {
        string filePath = "PieceTableSampleText.txt";
        
        FileReader reader = new FileReader();
        
        string expectedText = reader.ReadDataFromFile(filePath);
        
        IPieceTable pieceTable = new PieceTableDataStructure(filePath);

        string actual = pieceTable.getText();
        
        Assert.That(actual, Is.EqualTo(expectedText));

    }
    
    [Test]
    public void TestPieceTableInsertAtEnd()
    {
        string addText = "Your application to register a band called Sargent Peppers lonely hearts band is denied.";
        
        string filePath = "PieceTableSampleText.txt";
        
        FileReader reader = new FileReader();

        string originText = reader.ReadDataFromFile(filePath);

        int index = originText.Length;

        string expectedText = $"{originText}{addText}";
        
        IPieceTable pieceTable = new PieceTableDataStructure(filePath);

        pieceTable.insertText(index,addText);

        string actual = pieceTable.getText();
        
        Assert.That(actual, Is.EqualTo(expectedText));

    }
    
    [Test]
    public void TestPieceTableInsertAtBegining()
    {
        string addText = "Email Body:";
        
        string filePath = "PieceTableSampleText.txt";
        
        FileReader reader = new FileReader();

        string originText = reader.ReadDataFromFile(filePath);

        int index = 0;

        string expectedText = $"{addText}{originText}";
        
        IPieceTable pieceTable = new PieceTableDataStructure(filePath);

        pieceTable.insertText(index,addText);

        string actual = pieceTable.getText();
        
        Assert.That(actual, Is.EqualTo(expectedText));

    }
    
    [Test]
    public void TestPieceTableInsertBetweenPieces()
    {
        string addText = ".";
        string addText2 = " you have the wrong address";

        string filePath = "PieceTableSampleText.txt";
        
        FileReader reader = new FileReader();

        string originText = reader.ReadDataFromFile(filePath);

        int index = originText.Length;

        IPieceTable pieceTable = new PieceTableDataStructure(filePath);

        pieceTable.insertText(index,addText);
        
        pieceTable.insertText(index,addText2);

        string expectedText = $"{originText}{addText2}{addText}";

        string actual = pieceTable.getText();
        
        Assert.That(actual, Is.EqualTo(expectedText));

    }
    
    [Test]
    public void TestPieceTableInsertBetweenOriginalText()
    {
        string addText = "X";
        
        string filePath = "HelloWorld.txt";
        
        FileReader reader = new FileReader();

        string originText = reader.ReadDataFromFile(filePath);

        int index = 4;
        
        string expectedText = $"HellXo World!";
        
        IPieceTable pieceTable = new PieceTableDataStructure(filePath);

        pieceTable.insertText(index,addText);

        string actual = pieceTable.getText();
        
        Assert.That(actual, Is.EqualTo(expectedText));

    }

    [Test]
    public void TestPieceTableInsertBetweenOriginalTextTwo()
    {
        string addText = "XX";
        
        string filePath = "HelloWorld.txt";
        
        FileReader reader = new FileReader();

        string originText = reader.ReadDataFromFile(filePath);

        int index = 4;
        
        string expectedText = $"HellXXo World!";
        
        IPieceTable pieceTable = new PieceTableDataStructure(filePath);

        pieceTable.insertText(index,addText);

        string actual = pieceTable.getText();
        
        Assert.That(actual, Is.EqualTo(expectedText));

    }

    [Test]
    public void TestPieceTableInsertShorterStringBetweenAddText()
    {
        string addText = "XX";
        string addText2 = "V";
        
        string filePath = "HelloWorld.txt";
        
        FileReader reader = new FileReader();

        string originText = reader.ReadDataFromFile(filePath);

        int index = 4;
        
        string expectedText = $"HellXVXo World!";
        
        IPieceTable pieceTable = new PieceTableDataStructure(filePath);

        pieceTable.insertText(index,addText);
        
        pieceTable.insertText(index+1,addText2);
        
        string actual = pieceTable.getText();
        
        Assert.That(actual, Is.EqualTo(expectedText));

    }
    [Test]
    public void TestPieceTableInsertLongerStringBetweenEvenStringAddText()
    {
        string addText = "XX";
        string addText2 = "VVVV";
        //string addText3 = "Z";

        string filePath = "HelloWorld.txt";
        
        FileReader reader = new FileReader();

        string originText = reader.ReadDataFromFile(filePath);

        int index = 4;
        
        string expectedText = $"HellXVVVVXo World!";
        
        IPieceTable pieceTable = new PieceTableDataStructure(filePath);

        pieceTable.insertText(index,addText);
        
        pieceTable.insertText(index+1,addText2);
        
        //pieceTable.insertText(index+2,addText3);

        string actual = pieceTable.getText();
        
        Assert.That(actual, Is.EqualTo(expectedText));

    }
    [Test]
    public void TestPieceTableInsertLongerStringBetweenOddfAddText()
    {
        string addText = "XXX";
        string addText2 = "VVVV";
       //string addText3 = "Z";

        string filePath = "HelloWorld.txt";
        
        FileReader reader = new FileReader();

        string originText = reader.ReadDataFromFile(filePath);

        int index = 4;
        
        string expectedText = $"HellXVVVVXXo World!";
        
        IPieceTable pieceTable = new PieceTableDataStructure(filePath);

        pieceTable.insertText(index,addText);
        
        pieceTable.insertText(index+1,addText2);
        
        //pieceTable.insertText(index+2,addText3);

        string actual = pieceTable.getText();
        
        Assert.That(actual, Is.EqualTo(expectedText));

    }
    
    
    
    [Test]
    public void TestPieceTableInsertBetweenAddTextThrice()
    {
        string addText = "XX";
        string addText2 = "VVVV";
        string addText3 = "Z";

        string filePath = "HelloWorld.txt";
        
        /*
         *
         * Hello World!
         * HellXXo World!
         * HellXVVVVXo World!
         * HellXVZVVVXo World!
         * 
         */
        
        
        FileReader reader = new FileReader();

        string originText = reader.ReadDataFromFile(filePath);

        int index = 4;
        
        string expectedText = $"HellXVZVVVXo World!";
        
        IPieceTable pieceTable = new PieceTableDataStructure(filePath);

        pieceTable.insertText(index,addText);
        
        pieceTable.insertText(index+1,addText2);
        
        pieceTable.insertText(index+2,addText3);

        string actual = pieceTable.getText();
        
        Assert.That(actual, Is.EqualTo(expectedText));

    }

    
    
    [Test]
    public void TestPieceTableInsertBetweenAddTextFourTimes()
    {
        string addText = "XX";
        string addText2 = "VVVV";
        string addText3 = "Z";

        string filePath = "HelloWorld.txt";
        
        /*
         *
         * Hello World!
         * HellXXo World!
         * HellXVVVVXo World!
         * HellXVZVVVXo World!
         * HellXVZVXXVVXo World!
         */
        
        
        FileReader reader = new FileReader();

        string originText = reader.ReadDataFromFile(filePath);

        int index = 4;
        
        string expectedText = $"HellXVZVXXVVXo World!";
        
        IPieceTable pieceTable = new PieceTableDataStructure(filePath);

        pieceTable.insertText(index,addText);
        
        pieceTable.insertText(index+1,addText2);
        
        pieceTable.insertText(index+2,addText3);
        pieceTable.insertText(index+4,addText);

        string actual = pieceTable.getText();
        
        Assert.That(actual, Is.EqualTo(expectedText));

    }
    [Test]
    public void TestPieceTableInsertBetweenAddTextFiveHundredTimes()
    {
        string addText = "XX";

        string filePath = "HelloWorld.txt";
        
        FileReader reader = new FileReader();

        string originText = reader.ReadDataFromFile(filePath);

        int index = 4;
        
        IPieceTable pieceTable = new PieceTableDataStructure(filePath);

        string addingText = string.Empty;
        
        for (int i = 0; i < 500; i++)
        {
            addingText += addText;
            pieceTable.insertText(index+i,addText);
        }
        
        string expectedText = $"Hell{addingText}o World!";
        Console.WriteLine(expectedText);
        
        string actual = pieceTable.getText();
        
        Assert.That(actual, Is.EqualTo(expectedText));

    }
     
    [Test]
    public void TestPieceTableDeleteTextFromNewDoc()
    {
        string filePath = "PieceTableSampleText.txt";
        IPieceTable pieceTable = new PieceTableDataStructure(filePath);
        
        string expectedText = pieceTable.getText();
        
        int lengthBeforeDelete = pieceTable.getText().Length;
        
        // delete a charecter that does not exist to test that the file does not change
        
        pieceTable.deleteText(expectedText.Length,expectedText.Length+1);
        
        int lengthAfterDelete = pieceTable.getText().Length;
        
        Assert.That(lengthBeforeDelete, Is.EqualTo(lengthAfterDelete));
        
        Assert.That(expectedText, Is.EqualTo(pieceTable.getText()));

    }
    
    
    [Test]
    public void TestPieceTableDeleteSingleCharecterFromExistingDoc()
    {
        string filePath = "PieceTableSampleText.txt";
        //Dear Sargent Pepper,
        string expectedText = "Dear Sargent Pepper";
        
        IPieceTable pieceTable = new PieceTableDataStructure(filePath);

        pieceTable.deleteText(pieceTable.getText().Length-1,pieceTable.getText().Length);

        string actual = pieceTable.getText();
        
        Assert.That(actual, Is.EqualTo(expectedText));

    }
    
    [Test]
    public void TestPieceTableDeleteMultipleFromEndOfExistingDoc()
    {
        string filePath = "PieceTableSampleText.txt";
        //Dear Sargent Pepper,
        string expectedText = "Dear";
        
        IPieceTable pieceTable = new PieceTableDataStructure(filePath);

        pieceTable.deleteText(4,pieceTable.getText().Length);

        string actual = pieceTable.getText();

        Assert.That(actual, Is.EqualTo(expectedText));

    }
    [Test]
    public void TestPieceTableDeleteSingleCharFromStartOfExistingDoc()
    {
        string filePath = "PieceTableSampleText.txt";
        //Dear Sargent Pepper,
        string expectedText = "ear Sargent Pepper,";
        
        IPieceTable pieceTable = new PieceTableDataStructure(filePath);

        pieceTable.deleteText(0,1);

        string actual = pieceTable.getText();

        Assert.That(actual, Is.EqualTo(expectedText));

    }
    [Test]
    public void TestPieceTableDeleteMultipleFromStartOfExistingDoc()
    {
        string filePath = "PieceTableSampleText.txt";
        //Dear Sargent Pepper,
        string expectedText = "Sargent Pepper,";
        
        IPieceTable pieceTable = new PieceTableDataStructure(filePath);

        pieceTable.deleteText(0,5);

        string actual = pieceTable.getText();

        Assert.That(actual, Is.EqualTo(expectedText));

    }
    
    [Test]
    public void TestPieceTableDeleteSingleFromBetweenExistingDoc()
    {
        string filePath = "PieceTableSampleText.txt";
        //Dear Sargent Pepper,
        string expectedText = "Dear argent Pepper,";
        
        IPieceTable pieceTable = new PieceTableDataStructure(filePath);

        pieceTable.deleteText(5,6);

        string actual = pieceTable.getText();

        Assert.That(actual, Is.EqualTo(expectedText));

    }
    [Test]
    public void TestPieceTableDeleteEntirePieceExistingDoc()
    {
        string filePath = "PieceTableSampleText.txt";
        //Dear Sargent Pepper,
        string expectedText = "";
        
        IPieceTable pieceTable = new PieceTableDataStructure(filePath);

        pieceTable.deleteText(0,pieceTable.getText().Length );

        string actual = pieceTable.getText();

        Assert.That(actual, Is.EqualTo(expectedText));
        
        
        
    }
    
    [Test]
    public void TestPieceTableDeleteBetweenAddtoOrginBufferPiecesExistingDoc()
    {
        string filePath = "PieceTableSampleText.txt";
        //Dear Sargent  Pepper,   
        string preText = "Dear Sargent Jefferson Pepper,";
        string expectedText = preText[..19] + preText[26..];
        string expectedText2 = preText[..19] + preText[22..];
        
        string addText = " Jefferson";
        int index = 12;
        
        IPieceTable pieceTable = new PieceTableDataStructure(filePath);
        
        pieceTable.insertText(index,addText);
        
        string textSofar =  pieceTable.getText();
        
        pieceTable.deleteText(19,26 );

        string actual = pieceTable.getText();

        Assert.That(actual, Is.EqualTo(expectedText));
        
    }
    
    
    [Test]
    public void TestPieceTableDeleteBetweenOriginToAddBufferPiecesExistingDoc()
    {
        string filePath = "PieceTableSampleText.txt";
        //Dear Sargent  Pepper,   
       
        // string expectedText = ;
        
        string addText = " Jefferson";
        
        int index = 15;
        
        IPieceTable pieceTable = new PieceTableDataStructure(filePath);
        
        pieceTable.insertText(index,addText);

        string expectedText = pieceTable.getText();
        Console.WriteLine(expectedText);
       /* 
        string textWithCharNums = string.Empty;
        for (int i = 0; i < expectedText.ToCharArray().Length; i++)
        {
            
            textWithCharNums += $"{i}-{expectedText[i]} ";
            
        }*/
        //Console.WriteLine(textWithCharNums);
        expectedText = expectedText[..24] + expectedText[28..];
        Console.WriteLine(expectedText);
        
        string textSofar =  pieceTable.getText();
        
        pieceTable.deleteText(24,28);
        Console.WriteLine(pieceTable.getText());
        string actual = pieceTable.getText();

        Assert.That(actual, Is.EqualTo(expectedText));
        
    }
    
    
    [Test]
    public void TestPieceTableDeleteBetweenManyPiecesExistingDoc()
    {
        string filePath = "SampleOriginal.txt";
        //Dear Sargent  Pepper,   
       
        string expectedText = "a0b1c2d3e4f5g6h7i89                                                     ";
        /*
         *
         * 0123456789
         * a0123456789
         * a0b123456789
         * a0b1c23456789
         */
        // string addText = "abcdefghij";
        string addText = "abcdefghi";
        int increment = 2;
        int index = 0;
        
        IPieceTable pieceTable = new PieceTableDataStructure(filePath);
        
        Console.WriteLine(addText.Length);
        
        foreach (var chr in addText.ToCharArray())
        {
            pieceTable.insertText(index,chr.ToString());
            
            index += increment;

        }

        int breakhere;

        //string expectedText = pieceTable.getText();
        Console.WriteLine(expectedText);
        /*
         string textWithCharNums = string.Empty;
         for (int i = 0; i < expectedText.ToCharArray().Length; i++)
         {

             textWithCharNums += $"{i}-{expectedText[i]} ";

         }*/
        //Console.WriteLine(textWithCharNums);
        
        Console.WriteLine(expectedText);
        
        //string textSofar =  pieceTable.getText();
        
        //pieceTable.deleteText(24,28);
        //Console.WriteLine(pieceTable.getText());
        string actual = pieceTable.getText();

        Assert.That(actual, Is.EqualTo(expectedText));
        
    }

    
    [Test]
    public void TestPieceTableDeleteFromOriginToConfirmOriginToAddIsCorrect()
    {
        string filePath = "PieceTableSampleTextPostInsert.txt";
        //Dear Sargent  Pepper,   
       
        // string expectedText = ;
        
        string addText = " Jefferson";
        
        int index = 15;
        
        IPieceTable pieceTable = new PieceTableDataStructure(filePath);
        
        pieceTable.insertText(index,addText);

        string expectedText = pieceTable.getText();
        Console.WriteLine(expectedText);
        /*
         string textWithCharNums = string.Empty;
         for (int i = 0; i < expectedText.ToCharArray().Length; i++)
         {

             textWithCharNums += $"{i}-{expectedText[i]} ";

         }*/
        //Console.WriteLine(textWithCharNums);
        expectedText = expectedText[..24] + expectedText[28..];
        Console.WriteLine(expectedText);
        
        string textSofar =  pieceTable.getText();
        
        pieceTable.deleteText(24,28);
        Console.WriteLine(pieceTable.getText());
        string actual = pieceTable.getText();

        Assert.That(actual, Is.EqualTo(expectedText));
        
    }
}