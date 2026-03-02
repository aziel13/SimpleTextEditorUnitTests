using System.Text;
using SimpleTextEditor.Utilities;

namespace SimpleTextEditorUnitTests;

[TestFixture]
public class FileReaderTest
{
    
    [Test]
    public void TestFileExists()
    {
        
        string fileName = "SampleData.txt";

        bool expected = true;
        
        FileReader fileReader = new FileReader();
        bool actual = fileReader.FileExists(fileName);
        
        Assert.That(actual, Is.EqualTo(expected));

    }
    
    [Test]
         public void TestReadFile()
         {
     
             string fileName = "SampleData.txt";
     
             string expected = """
                               Lorem ipsum dolor sit amet, consectetur adipiscing elit. Pellentesque venenatis vel metus ac euismod. Proin ut ligula quis nunc tincidunt tincidunt. Morbi bibendum commodo elit, vel semper mauris. Integer non pretium lectus. Duis in tristique dolor. Sed a tempus turpis, id iaculis turpis. Maecenas sed lobortis velit. Fusce rutrum enim vitae sollicitudin cursus. Aliquam aliquam vitae metus id dapibus. Nam dictum non tellus at laoreet. Nam vehicula dolor a interdum pellentesque. Nam eget lacus porttitor, feugiat felis quis, euismod tellus.
                               
                               Nam in vulputate urna. Vivamus tellus tellus, molestie vel ex non, efficitur tristique nisi. In vel massa volutpat, lobortis dolor sed, aliquam turpis. Ut at augue luctus dolor condimentum mattis. Lorem ipsum dolor sit amet, consectetur adipiscing elit. Sed nisl turpis, pretium at tincidunt at, pellentesque sit amet libero. Sed gravida enim vitae consectetur facilisis. Ut non tempus nulla, in posuere leo.
                               
                               Ut at finibus ex. Quisque non rhoncus ante. Phasellus volutpat risus sed metus eleifend varius. Maecenas posuere neque eu interdum lacinia. Donec tempus in mi ac fermentum. Aliquam quis eleifend magna, ut molestie purus. Donec risus metus, pharetra id fermentum eu, pulvinar a lectus. Donec sed felis nec velit ornare rutrum et quis massa. Nam nec massa in metus consectetur luctus ac in diam. Aliquam erat volutpat. Proin quis rhoncus urna, sit amet euismod mauris. Aliquam ac dapibus purus.
                               
                               Morbi a mi tincidunt, iaculis justo nec, vestibulum mi. Fusce semper, lacus vitae accumsan semper, odio sem egestas sem, sit amet efficitur sapien diam eu turpis. In ac nibh at tellus consequat pharetra eget et lorem. Quisque eu lacus pulvinar, eleifend nulla quis, pulvinar lacus. Phasellus dictum tortor sapien. Mauris feugiat, risus volutpat accumsan rhoncus, neque lectus tempor dui, eget vestibulum erat nisi at metus. Sed elementum nisi a dolor gravida pellentesque. Vestibulum at ante scelerisque, iaculis lectus eget, faucibus lorem. Suspendisse placerat dolor quam, ac rhoncus sapien posuere et. Vestibulum ac tincidunt erat. Ut auctor, ante sit amet aliquam hendrerit, diam nisl faucibus est, eget posuere est lorem pellentesque nisi. Proin blandit mattis libero non pellentesque. Quisque eget nibh placerat, vulputate dolor eu, dictum nibh.
                               
                               Donec vitae posuere nulla, in convallis dui. Mauris et est vel elit condimentum iaculis. Aliquam aliquam, dui id auctor posuere, est quam vestibulum nunc, eu dapibus erat odio non nunc. Ut nulla urna, tempor eu tortor in, egestas feugiat arcu. Proin tempus eget sem vel egestas. Etiam semper enim in imperdiet congue. Morbi condimentum lectus elementum, bibendum leo in, rhoncus elit. Nulla lacus metus, mattis vitae elit ut, varius faucibus nisl. Nulla facilisi. Cras nec tortor varius, efficitur eros id, semper urna. Class aptent taciti sociosqu ad litora torquent per conubia nostra, per inceptos himenaeos. Nullam eu bibendum arcu, in semper nibh. Vivamus dapibus magna et libero vulputate, ac molestie arcu euismod. Class aptent taciti sociosqu ad litora torquent per conubia nostra, per inceptos himenaeos. Vestibulum lacinia pulvinar nulla, ut euismod erat.
                               """;
             FileReader fileReader = new FileReader();
             string actual = fileReader.ReadDataFromFile(fileName);
             
             Assert.That(actual, Is.EqualTo(expected));
     
         }
         
          [Test]
    public void TestReadFileStream()
    {

        string fileName = "SampleData.txt";
        
        Stream expected = new FileStream(fileName, FileMode.Open, FileAccess.Read);
        
        FileReader fileReader = new FileReader();
        Stream actual = fileReader.OpenReadStream(fileName) ;
        
        Assert.That(actual, Is.EqualTo(expected));
        
        expected.Dispose();
        actual.Dispose();

    }
}