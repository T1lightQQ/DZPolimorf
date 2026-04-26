namespace DZPolimorf
{
    class Program
    {
        static void Main()
        {
            // №1 ЛЮди
            var student = new Student("Иван", 20, 2, "П-21");
            Console.WriteLine(student.Info());

            var teacher = new Teacher("Не Иван", 45, 20, 2, 15000);
            Console.WriteLine(teacher.Info());
            Console.WriteLine($"ЗП: {teacher.Salary()}");

            Console.WriteLine();

            // №2 Транспорт
            var bus = new Bus("A123", 50, 60, 100);
            Console.WriteLine(bus.Info());
            Console.WriteLine($"Дистанция: {bus.Distance()} км");

            var trolley = new Trolleybus("T45", 40, 50, 300);
            Console.WriteLine(trolley.Info());
            Console.WriteLine($"Дистанция: {trolley.Distance()} км");

            Console.WriteLine();

            // № Фигуры
            var tri = new Triangle(3, 4, 5);
            var sq = new Square(5);
            var rh = new Rhombus(4, 3);
            var rect = new Rectangle(4, 6);
            var par = new Parallelogram(5, 3, 4);
            var trap = new Trapecia(6, 4, 3, 3, 2);
            var cir = new Circle(3);
            var el = new Ellipse(5, 3);

            Console.WriteLine($"Треугольник S: {tri.Area()}, P: {tri.Perim()}");
            Console.WriteLine($"Квадрат S: {sq.Area()}, P: {sq.Perim()}");
            Console.WriteLine($"Ромб S: {rh.Area()}, P: {rh.Perim()}");
            Console.WriteLine($"Прямоугольник S: {rect.Area()}, P: {rect.Perim()}");
            Console.WriteLine($"Парралелограмм S: {par.Area()}, P: {par.Perim()}");
            Console.WriteLine($"Трапеция S: {trap.Area()}, P: {trap.Perim()}");
            Console.WriteLine($"Круг S: {cir.Area()}, P: {cir.Perim()}");
            Console.WriteLine($"Эллпис: {el.Area()}, P: {el.Perim()}");

            var comp = new SostavFigure(10);

            comp.Add(tri);
            comp.Add(sq);
            comp.Add(rect);
            comp.Add(cir);

            Console.WriteLine($"Составная фигура S: {comp.Area()}");
        }
    }
}
