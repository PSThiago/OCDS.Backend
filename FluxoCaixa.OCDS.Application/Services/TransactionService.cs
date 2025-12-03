using FluxoCaixa.OCDS.Domain.Entities;
using FluxoCaixa.OCDS.Domain.Interfaces.Repositories;
using FluxoCaixa.OCDS.Application.DTOs;
using FluxoCaixa.OCDS.Application.Interfaces;
using FluxoCaixa.OCDS.Application.Settings;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using System.Linq;
using Microsoft.IdentityModel.Tokens;

namespace FluxoCaixa.OCDS.Application.Services
{
    public class TransactionService(
        ITransactionRepository transactionRepository,
        ICategoryService categoryService,
        IOptions<StorageSettings> storageOptions) : ITransactionService
    {
        private readonly StorageSettings _storageSettings = storageOptions.Value;

        public async Task<TransactionResponseDTO> CreateAsync(TransactionCreateDTO dto, string user)
        {
            string? receiptUrl = null;
            string? receiptFileName = null;
            string? receiptContentType = null;

            if (dto.Comprovante is not null)
            {
                (receiptUrl, receiptFileName, receiptContentType) = await SaveReceiptAsync(dto.Comprovante);
            }

            var category = await categoryService.GetByIdAsync(dto.CategoryId)
                ?? throw new KeyNotFoundException("Não foi possível identificar a categoria informada.");
                

            var transaction = new Transaction
            {
                TransactionDate = dto.TransactionDate,
                Description = dto.Description,
                Amount = dto.Amount,
                IsIncome = dto.IsIncome,
                CategoryId = dto.CategoryId,
                MemberId = dto.MemberId,
                CreatedBy = user,
                ReceiptUrl = receiptUrl,
                ReceiptFileName = receiptFileName,
                ReceiptContentType = receiptContentType
            };

            await transactionRepository.CreateAsync(transaction);

            return new TransactionResponseDTO
            {
                Id = transaction.Id,
                TransactionDate = transaction.TransactionDate,
                Description = transaction.Description,
                Category = category.Title,
                Amount = transaction.Amount,
                IsIncome = transaction.IsIncome,
                CreatedAt = transaction.CreatedAt,
                CreatedBy = transaction.CreatedBy,
                ReceiptPath = transaction.ReceiptUrl,
                ReceiptFileName = transaction.ReceiptFileName,
                ReceiptContentType = transaction.ReceiptContentType
            };
        }

        public async Task<TransactionResponseDTO?> UpdateAsync(TransactionUpdateDTO dto, string user)
        {
            string? receiptUrl = null;
            string? receiptFileName = null;
            string? receiptContentType = null;

            var transaction = await transactionRepository.GetByIdAsync(dto.TransactionId);

            if(transaction is null)
            {
                return null;
            }

            if (dto.Comprovante is not null)
            {
                (receiptUrl, receiptFileName, receiptContentType) = await SaveReceiptAsync(dto.Comprovante);
                transaction.ReceiptUrl = receiptUrl;
                transaction.ReceiptFileName = receiptFileName;
                transaction.ReceiptContentType = receiptContentType;
            }

            transaction.TransactionDate = dto.TransactionDate ?? transaction.TransactionDate;
            transaction.Description = dto.Description.IsNullOrEmpty() ? transaction.Description : dto.Description;
            transaction.CategoryId = dto.CategoryId ?? transaction.CategoryId;
            transaction.Amount = dto.Amount ?? transaction.Amount;
            transaction.IsIncome = dto.IsIncome ?? transaction.IsIncome;
            transaction.UpdatedBy = user;

            await transactionRepository.UpdateAsync(transaction);

            return new TransactionResponseDTO
            {
                Id = transaction.Id,
                TransactionDate = transaction.TransactionDate,
                Description = transaction.Description,
                Amount = transaction.Amount,
                IsIncome = transaction.IsIncome,
                Category = transaction.Category?.Title ?? string.Empty,
                UpdatedBy = transaction.UpdatedBy,
                UpdatedAt = transaction.UpdatedAt,
                ReceiptPath = transaction.ReceiptUrl,
                ReceiptFileName = transaction.ReceiptFileName,
                ReceiptContentType = transaction.ReceiptContentType
            };
        }

        public async Task<TransactionResponseDTO?> GetByIdAsync(Guid id)
        {
            var transaction = await transactionRepository.GetByIdAsync(id);
            if (transaction is null) return null;

            return new TransactionResponseDTO
            {
                Id = transaction.Id,
                TransactionDate = transaction.TransactionDate,
                Description = transaction.Description,
                Amount = transaction.Amount,
                IsIncome = transaction.IsIncome,
                CreatedAt = transaction.CreatedAt,
                CreatedBy = transaction.CreatedBy,
                ReceiptPath = transaction.ReceiptUrl,
                ReceiptFileName = transaction.ReceiptFileName,
                ReceiptContentType = transaction.ReceiptContentType
            };
        }

        public async Task<IEnumerable<TransactionResponseDTO>?> GetAllAsync(int page, int take)
        {
            var transactions = await transactionRepository.GetAllAsync(page, take);
            if (transactions is null || !transactions.Any()) return null;

            var transactionsResponse = transactions.Select(t => new TransactionResponseDTO
            {
                Id = t.Id,
                TransactionDate = t.TransactionDate,
                Description = t.Description,
                Category = t.Category?.Title ?? string.Empty,
                Amount = t.Amount,
                IsIncome = t.IsIncome,
                CreatedAt = t.CreatedAt,
                CreatedBy = t.CreatedBy,
                ReceiptPath = t.ReceiptUrl,
                ReceiptFileName = t.ReceiptFileName,
                ReceiptContentType = t.ReceiptContentType
            });

            return transactionsResponse;
        }

        private async Task<(string receiptUrl, string receiptFileName, string receiptContentType)> SaveReceiptAsync(IFormFile comprovante)
        {
            var basePath = _storageSettings.ReceiptsBasePath;

            // Se for relativo, usa o diretório atual da aplicação
            if (!Path.IsPathRooted(basePath))
                basePath = Path.GetFullPath(basePath, AppContext.BaseDirectory);

            var folderPath = Path.Combine(basePath, DateTime.UtcNow.Year.ToString(), DateTime.UtcNow.Month.ToString("00"));
            Directory.CreateDirectory(folderPath);

            var uniqueFileName = $"{Guid.NewGuid()}{Path.GetExtension(comprovante.FileName)}";
            var fullPath = Path.Combine(folderPath, uniqueFileName);

            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await comprovante.CopyToAsync(stream);
            }

            var relativeUrl = Path.Combine(
                DateTime.UtcNow.Year.ToString(),
                DateTime.UtcNow.Month.ToString("00"),
                uniqueFileName
            ).Replace("\\", "/");

            return (relativeUrl, comprovante.FileName, comprovante.ContentType);
        }
    }
}
