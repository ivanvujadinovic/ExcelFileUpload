using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient; // Specifično za SQL Server
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;

namespace ExcelFIleUpload.DAL
{
    public class DataAccess : IDataAccess
    {
        private readonly string _connectionString;

        public DataAccess(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
            if (string.IsNullOrEmpty(_connectionString))
            {
                throw new ArgumentNullException("Connection string 'DefaultConnection' not found in configuration.");
            }
        }

        // Pomoćna metoda za otvaranje veze i izvršavanje asinhronih akcija
        private async Task ExecuteDbActionAsync(Func<IDbConnection, Task> action)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                await action(connection);
            }
        }

        public async Task<IEnumerable<T>> LoadDataAsync<T>(Func<IDbConnection, IDbCommand> createCommand, Func<IDataReader, T> mapRow)
        {
            var data = new List<T>();
            await ExecuteDbActionAsync(async connection =>
            {
                using (IDbCommand command = createCommand(connection))
                {
                    // Castovanje u SqlCommand za ExecuteReaderAsync
                    using (SqlDataReader reader = await ((SqlCommand)command).ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            data.Add(mapRow(reader));
                        }
                    }
                }
            });
            return data;
        }

        // Implementacija nove BulkInsertAsync metode
        public async Task<int> BulkInsertAsync<T>(IEnumerable<T> items, Func<IDbConnection, IDbCommand, T, IDbCommand> addParametersToCommand)
        {
            int totalRowsAffected = 0;
            if (items == null || !items.Any())
            {
                return totalRowsAffected;
            }

            await ExecuteDbActionAsync(async connection =>
            {
                // Uzimamo prvi item da bi kreirali osnovnu komandu za insert
                // Pretpostavka je da će SQL upit biti isti za sve item-e, samo se parametri menjaju
                var firstItem = items.First();

                // Morate u pozivajućem kodu (npr. ProductService) obezbediti SQL INSERT upit
                // i prvi set parametara kroz addParametersToCommand za prvi item
                using (IDbCommand command = addParametersToCommand(connection, connection.CreateCommand(), firstItem))
                {
                    // Uklonimo sve parametre koji su dodati za prvi item, 
                    // jer ćemo ih dodavati iznova za svaki item u petlji
                    // Ovo je hack, bolje bi bilo da addParametersToCommand resetuje komandu ili
                    // da se komanda kreira unutar petlje
                    command.Parameters.Clear();

                    // Pokrećemo transakciju za bolju performansu i atomičnost
                    // Svi inserti će biti ili uspešni ili nijedan neće
                    IDbTransaction transaction = connection.BeginTransaction();
                    command.Transaction = transaction; // Pridruži komandu transakciji

                    try
                    {
                        foreach (var item in items)
                        {
                            // Resetujemo parametre za svaki novi item
                            // Da bismo izbegli grešku da je parametar već dodat komandi
                            // Ovo zahteva da addParametersToCommand uvek dodaje nove parametre
                            command.Parameters.Clear();
                            addParametersToCommand(connection, command, item); // Dodaj parametre za trenutni item

                            totalRowsAffected += await ((SqlCommand)command).ExecuteNonQueryAsync();
                        }
                        transaction.Commit(); // Potvrdi transakciju ako je sve uspešno
                    }
                    catch
                    {
                        transaction.Rollback(); // Vrati sve promene u slučaju greške
                        throw; // Ponovo baci izuzetak naviše
                    }
                }
            });


            return totalRowsAffected;
        }
    }
}
