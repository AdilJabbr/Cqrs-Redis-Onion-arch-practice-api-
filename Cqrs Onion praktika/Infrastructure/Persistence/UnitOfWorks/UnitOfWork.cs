using Application.Interfaces.Repositories;
using Application.Interfaces.UnitOfWorks;
using Persistence.Context;
using Persistence.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.UnitOfWorks
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext appDbContext;
        public UnitOfWork(AppDbContext appDbContext) => this.appDbContext = appDbContext;

        public async ValueTask DisposeAsync() => await appDbContext.DisposeAsync();


        public int Save() => appDbContext.SaveChanges();
       

        public async Task<int> SaveAsync() => await appDbContext.SaveChangesAsync();
        

        IReadRepository<T> IUnitOfWork.GetReadRepository<T>() => new ReadRepository<T>(appDbContext);
        

        IWriteRepository<T> IUnitOfWork.GetWriteRepository<T>() => new WriteRepository<T>(appDbContext);
       
    }
}
