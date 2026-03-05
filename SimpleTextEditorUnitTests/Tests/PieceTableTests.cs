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

    /*
    [Test]
    public void TestPieceTableDelete()
    {
        
    }

    
    /*
    [Test]
    public void TestPieceTableOriginalBufferImmutablity()
    {
        
    }*/


    //test behaviors not class.
}