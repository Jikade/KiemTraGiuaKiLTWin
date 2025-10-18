using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUS
{
    public class DiaPhuongService
    {
        public List<DiaPhuong> GetAllIncludeTrangThai()
        {
            using (var db = new QLTinhHinhContext())
            {
                return db.DiaPhuongs.Include("TrangThai").OrderBy(d => d.MaDP).ToList();
            }
        }

        public DiaPhuong GetById(string maDP)
        {
            using (var db = new QLTinhHinhContext())
            {
                return db.DiaPhuongs.Include("TrangThai").FirstOrDefault(d => d.MaDP == maDP);
            }
        }

        public void Add(DiaPhuong dp)
        {
            using (var db = new QLTinhHinhContext())
            {
                db.DiaPhuongs.Add(dp);
                db.SaveChanges();
            }
        }

        public void Update(DiaPhuong dp)
        {
            using (var db = new QLTinhHinhContext())
            {
                var exist = db.DiaPhuongs.Find(dp.MaDP);
                if (exist == null) throw new Exception("Không tìm thấy thông tin địa phương");
                exist.TenDP = dp.TenDP;
                exist.SoCaNhiemMoi = dp.SoCaNhiemMoi;
                exist.MaTT = dp.MaTT;
                db.SaveChanges();
            }
        }

        public List<DiaPhuong> GetSortedByCases(bool descending)
        {
            using (var db = new QLTinhHinhContext())
            {
                if (descending) return db.DiaPhuongs.Include("TrangThai").OrderByDescending(d => d.SoCaNhiemMoi).ToList();
                return db.DiaPhuongs.Include("TrangThai").OrderBy(d => d.SoCaNhiemMoi).ToList();
            }
        }

        public List<DiaPhuong> GetNonNormal()
        {
            using (var db = new QLTinhHinhContext())
            {
                // Trạng thái "Bình thường" có MaTT = 1 theo script. Tốt nhất so sánh bằng tên.
                return db.DiaPhuongs.Include("TrangThai")
                         .Where(d => d.TrangThai.TenTT != "Bình thường")
                         .ToList();
            }
        }
    }
}
