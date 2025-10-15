using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_5_oop
{
    internal class Rectangle : IRectangle
    {


        public double Height { get; set ; }
        public double Width { get; set; }
        public double Area { get ; set ; }
    

        public Rectangle( double height, double width)
        {
            Height = height;
            Width = width;
            Area = Height * Width;
        }




        public void DisplayShapeInfo()
        {
            Console.WriteLine($"Rectangle: Width = {Width}, Height = {Height}, Area = {Area}");
        }
    }
}
