using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace otomasyon3
{
    public interface ICrud
    {
        void Add();
        void Update(int id);
        void Delete(int id);
    }
}
