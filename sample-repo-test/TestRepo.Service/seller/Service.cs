using Microsoft.EntityFrameworkCore;
using TetPee.Repository;
using TetPee.Repository.Entitties;

namespace TetPee.Service.seller;

public class Service : IService
{
    private readonly AppDbContext _context;

    public Service(AppDbContext context)
    {
        _context = context;
    }

    public async Task<string> CreateSeller(Request.CreateSellerRequest request)
    {
        var ExistSeller = await _context.sellers.Where(s => s.user.email == request.email).FirstOrDefaultAsync();

        if (ExistSeller != null)
        {
            throw new Exception("Seller already exist");
        }

        var newUser = new users()
        {
            email = request.email,
            password = request.password,
            role = "Seller",
        };
        _context.users.Add(newUser);
        int check = await _context.SaveChangesAsync();
        if (check > 0)
        {
            var newSeller = new sellers()
            {
                tax_code = request.tax_code,
                company_address = request.company_address,
                company_name = request.company_name,
                userId = newUser.Id,
            };
            _context.sellers.Add(newSeller);
            int checkResult = await _context.SaveChangesAsync();
            if (checkResult > 0)
            {
                return "success";
            }
        }

        return "fail";
    }

    public async Task<string> UpdateSeller(Guid userID, Request.UpdateSellerRequest request)
    {
        var ExistUser = await _context.users.Where(s => s.Id == userID).FirstOrDefaultAsync();
        if (ExistUser == null)
        {
            throw new Exception("User not found");
        }

        var ExistSeller = await _context.sellers.Where(s => s.userId == userID).FirstOrDefaultAsync();
        if (ExistSeller == null)
        {
            throw new Exception("Seller not found");
        }

        ExistUser.email = request.email;
        ExistUser.password = request.password;
        ExistSeller.tax_code = request.tax_code;
        ExistSeller.company_address = request.company_address;
        ExistSeller.company_name = request.company_name;

      int check =  await _context.SaveChangesAsync();
      if (check > 0)
      {
          return "success";
      }
        return "fail";
    }

    public async Task<string> DeleteSeller(Guid userID)
    {
        var ExistUser = await _context.users.Where(s => s.Id == userID).FirstOrDefaultAsync();
        if (ExistUser == null)
        {
            throw new Exception("User not found");
        }
        
        
        var sellerExist = await _context.sellers.Where(s => s.user.Id == userID).FirstOrDefaultAsync();
        if (sellerExist == null)
        {
            throw new Exception("Seller not found");
        }

        _context.sellers.Remove(sellerExist);
        int check = await _context.SaveChangesAsync();
        if (check > 0)
        {
            _context.users.Remove(ExistUser);
            int checkResult = await _context.SaveChangesAsync();
            if (checkResult > 0)
            {
                return "success";
            }
        }
        return "fail";
    }
}