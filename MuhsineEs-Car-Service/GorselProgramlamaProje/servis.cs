using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GorselProgramlamaProje
{
    internal class servis
    {
        public int ID {  get; set; }
        public string servisTalebi { get; set; }
        public DateTime randevuOlusturmaTarihi { get; set; }
        public DateTime randevuTarihi { get; set; }
        public int randevuOnay { get; set; }
        public string randevuRetSebep { get; set; }
        public int uyeID { get; set; }
        public int aracID { get; set; }
        public int yetkiliID { get; set; }
    }
}
