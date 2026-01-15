using Microsoft.EntityFrameworkCore;
using QLKyTucXa_DALE_.Context;
using QLKyTucXa_DALE_.DAO.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLKyTucXa_DALE_.DAO.Implement
{
    public class CRUD<T> : ICRUD<T> where T : class
    {
        // Biến _context này để các class con (PhongRepo...) có thể dùng ké nếu cần
        protected readonly QLKyTucXaDBContext _context;
        private readonly DbSet<T> _dbSet;

        public CRUD(QLKyTucXaDBContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }

        public IEnumerable<T> GetAll()
        {
            return _dbSet.ToList();
        }

        public T GetById(int id)
        {
            return _dbSet.Find(id);
        }

        public void Add(T entity)
        {
            try
            {
                _dbSet.Add(entity);
                _context.SaveChanges(); // Lưu ngay lập tức
            }
            catch (DbUpdateConcurrencyException)
            {
                // TODO: log
                throw;
            }
            catch (DbUpdateException)
            {
                // TODO: log
                throw;
            }
            catch (Exception)
            {
                // TODO: log
                throw;
            }
        }

        public void Update(T entity)
        {
            try
            {
                _dbSet.Attach(entity);
                _context.Entry(entity).State = EntityState.Modified;
                _context.SaveChanges();
            }
            catch (DbUpdateConcurrencyException)
            {
                // TODO: log
                throw;
            }
            catch (DbUpdateException)
            {
                // TODO: log
                throw;
            }
            catch (Exception)
            {
                // TODO: log
                throw;
            }
        }

        public void Delete(int id)
        {
            try
            {
                T entity = _dbSet.Find(id);
                if (entity != null)
                {
                    _dbSet.Remove(entity);
                    _context.SaveChanges();
                }
            }
            catch (DbUpdateConcurrencyException)
            {
                // TODO: log
                throw;
            }
            catch (DbUpdateException)
            {
                // TODO: log
                throw;
            }
            catch (Exception)
            {
                // TODO: log
                throw;
            }
        }

        public void Delete(T entity)
        {
            try
            {
                if (_context.Entry(entity).State == EntityState.Detached)
                {
                    _dbSet.Attach(entity);
                }
                _dbSet.Remove(entity);
                _context.SaveChanges();
            }
            catch (DbUpdateConcurrencyException)
            {
                // TODO: log
                throw;
            }
            catch (DbUpdateException)
            {
                // TODO: log
                throw;
            }
            catch (Exception)
            {
                // TODO: log
                throw;
            }
        }
    }
}
