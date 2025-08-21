using DocumentFormat.OpenXml.Office2010.Excel;
using Domain.Models;
using Domain.Request;
using Infra.Interfaces;
using Microsoft.Extensions.Configuration;
using Nest;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization.Metadata;
using System.Threading.Tasks;

namespace Infra.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly string _connectionString;
        public UserRepository(IConfiguration confingurarion)
        {
            _connectionString = confingurarion.GetConnectionString("DefaultConnection"); ;
        }
        public async Task<bool> Add(CreateUserRequest request) 
        {
            try
            {
                const string sql = @"INSERT INTO [dbo].[Users] ([Id], [Email]) 
                                    VALUES (@Name, @Email);";

                await using var connection = new SqlConnection(_connectionString);

                await connection.OpenAsync();
                await using var command = new SqlCommand(sql, connection);
                command.Parameters.Add(new SqlParameter("@Name", System.Data.SqlDbType.NVarChar, 150) { Value = request.Name });
                command.Parameters.Add(new SqlParameter("@Email", System.Data.SqlDbType.NVarChar, 150) { Value = request.Email });
                
                var result = await command.ExecuteScalarAsync();
           
                return true;

            }
            catch (Exception)
            {

                throw;
            }
        }

        public async Task<bool> Update(int id, UpdateUserRequest request) 
        {
            try
            {
                const string sql = @"UPDATE [dbo].[Users] SET [Name] = @Name, [Email]=@Email WHERE [Id] = @Id";
                await using var connection = new SqlConnection(_connectionString);

                await connection.OpenAsync();
                await using var command = new SqlCommand(sql, connection);
                command.Parameters.Add(new SqlParameter("@Name", System.Data.SqlDbType.Int, 150) { Value = request.Name });
                command.Parameters.Add(new SqlParameter("@Email", System.Data.SqlDbType.NVarChar, 150) { Value = request.Email });
                command.Parameters.Add(new SqlParameter("@Id", System.Data.SqlDbType.NVarChar, 150) { Value = id });

                var result = await command.ExecuteScalarAsync();

                return true;
            }
            catch (Exception)
            {

                throw;
            }
            
        }

        public async Task<User> GetById(int id) 
        {
            try
            {
                const string sql = @"SELECT [Id], [Name], [Email], [CreatedAt] FROM [dbo].[Users] WHERE [Id]=@Id";
                await using var connection = new SqlConnection(_connectionString);

                await connection.OpenAsync();
                await using var command = new SqlCommand(sql, connection);
                command.Parameters.Add(new SqlParameter("@Id", System.Data.SqlDbType.Int) { Value = id });
                await using var reader = await command.ExecuteReaderAsync();
                
                if(await reader.ReadAsync())
                {
                    var user = new User
                    {
                        Id = reader.GetInt32(0),
                        Name = reader.GetString(1),
                        Email = reader.GetString(2),
                        CreatedAt = reader.GetDateTime(3)
                    };
                    return user;
                }
                return null;
            }

            catch (Exception)
            {

                throw;
            }
        
        }

    }
}
