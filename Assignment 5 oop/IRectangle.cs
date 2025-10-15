using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_5_oop
{
    internal interface IRectangle: IShape
    {
        public double Height { get; set; }
        public double Width { get; set; }
    }
}
