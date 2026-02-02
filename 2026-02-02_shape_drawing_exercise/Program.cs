using App.Classes;

internal class Program
{
    static void Main()
    {
        Circle circle = new Circle();
        Rectangle rectangle = new Rectangle();
        Triangle triangle = new Triangle();

        circle.Draw();
        rectangle.Draw();
        triangle.Draw();
    }
}