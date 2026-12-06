public abstract class Document
{
    public string Author { get; set; }
    public abstract void Render();

}

public class TextDocument : Document
{
    public string Content { get; set; }

    public override void Render()
    {
        Console.WriteLine($"Рендеринг текстового документа (Автор: {Author}): {Content}");
    }
}
public class ImageDocument : Document
{
    public string Resolution { get; set; }


    public override void Render()
    {
        Console.WriteLine($"Рендеринг изображения (Автор: {Author}) с разрешением {Resolution}");
    }
}


class Program
{
    static void Main()
    {
        List<Document> documents = new List<Document>();


        documents.Add(new TextDocument { Author = "Иван Петров", Content = "Отчёт за год" });
        documents.Add(new ImageDocument { Author = "Анна Сидорова", Resolution = "1920x1080" });




        foreach (Document doc in documents)
        {
            doc.Render();
        }

    }
}
