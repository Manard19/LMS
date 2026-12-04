using DalilAcademy.Core.DTOs;
using DalilAcademy.Core.DTOs.Courses;
using DalilAcademy.Core.DTOs.Enrollments;
using DalilAcademy.Core.DTOs.Students;
using DalilAcademy.Core.Entities;
using DalilAcademy.Core.Exceptions;
using DalilAcademy.Core.Repository;
using DalilAcademy.Infra.Data;
using Microsoft.EntityFrameworkCore;
using Npgsql;
namespace DalilAcademy.Infra.Repository;

public class PaymentRepository(AppDbContext db)
    : IPaymentRepository
{
    public async Task<Payment> CreateAsync(Payment payment)
    {
        db.Payments.Add(payment);
        await db.SaveChangesAsync();

        return payment;
    }

    public async Task<Payment?> GetByIdAsync(int id)
    {
        return await db.Payments
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<Payment?> GetLatestCreatedAsync(int enrollmentId)
    {
        return await db.Payments
            .Where(p => p.EnrollmentId == enrollmentId &&
                        p.Status == PaymentStatus.Created)
            .OrderByDescending(p => p.CreatedAt)
            .FirstOrDefaultAsync();
    }

    public async Task UpdateAsync(Payment payment)
    {
        await db.SaveChangesAsync();
    }
}