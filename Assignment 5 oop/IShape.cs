using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_5_oop
{
    internal interface IShape
    {
        public double Area { get; set; }
        public void DisplayShapeInfo();
    }
}
