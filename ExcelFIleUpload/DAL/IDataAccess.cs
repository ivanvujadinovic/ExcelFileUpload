using System.Data;

namespace ExcelFIleUpload.DAL
{
    public interface IDataAccess
    {
        // Generička metoda za učitavanje liste objekata iz baze
        // T je tip objekta (npr. Product)
        // Func<IDbConnection, IDbCommand> createCommand: delegat za kreiranje SQL komande
        // Func<IDataReader, T> mapRow: delegat za mapiranje jednog reda iz DataReader-a u objekat tipa T
        Task<IEnumerable<T>> LoadDataAsync<T>(Func<IDbConnection, IDbCommand> createCommand, Func<IDataReader, T> mapRow);

        // Nova metoda za masovni insert, prima listu objekata koje treba ubaciti
        // i Func delegat koji zna kako da kreira komandu sa parametrima za te objekte
        Task<int> BulkInsertAsync<T>(IEnumerable<T> items, Func<IDbConnection, IDbCommand, T, IDbCommand> addParametersToCommand);
    }
}
