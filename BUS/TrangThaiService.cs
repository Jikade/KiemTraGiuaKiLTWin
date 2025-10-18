using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUS
{
    public class TrangThaiService
    {
        public List<TrangThai> GetAll()
        {
            using (var db = new QLTinhHinhContext())
            {
                return db.TrangThais.OrderBy(t => t.MaTT).ToList();
            }
        }

        public TrangThai GetById(int id)
        {
            using (var db = new QLTinhHinhContext())
            {
                return db.TrangThais.Find(id);
            }
        }
    }
}
