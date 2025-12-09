using Manufacture_DE_Bychikhin4IS_32.Model;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace Manufacture_DE_Bychikhin4IS_32
{
    /// <summary>
    /// Логика взаимодействия для App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static Entities context = new Entities();
        public static SystemUser CurrentUser { get; set; }
    }
}
