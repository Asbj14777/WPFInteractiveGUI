using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace WPFDialogGUI
{
    public class FlowerSort
    {
        public string Name { get; set; }    
        public string PicturePath { get; set; } 
        public int ProductionTime { get; set;  }
        public int HalfLifeTime { get; set; }
        public int Size { get; set; }


        public static List<FlowerSort> FlowerSorts { get; set; } = new List<FlowerSort>();  

        public FlowerSort(string name, string picturePath, int productionTime, int halfLifeTime, int size)
        {
            Name = name;
            PicturePath = picturePath;
            ProductionTime = productionTime;
            HalfLifeTime = halfLifeTime;
            Size = size;
        }
        public void AddSort(FlowerSort sort) => FlowerSorts.Add(sort);
        public override string ToString() => $"{Name};{PicturePath};{ProductionTime};{HalfLifeTime};{Size}" + Environment.NewLine; 

        public void ShowAllFlowers()
        {
            foreach (var sort in FlowerSorts)
            {
                MessageBox.Show(sort.ToString());
            }
        }

    }
}
