using System.Collections.Generic;
using UnityEngine;
using Mono.Data.Sqlite;
using System.Data;
using System.IO;

public class DatabaseManager : MonoBehaviour
{
    public string databaseName = "ngli_structure.db";
    private string dbPath;
    
    void Awake()
    {
        // Database path in StreamingAssets folder
        dbPath = Path.Combine(Application.streamingAssetsPath, databaseName);
        
        #if UNITY_EDITOR
        // In editor, use the database folder
        dbPath = Path.Combine(Application.dataPath, "../database", databaseName);
        #endif
    }
    
    public List<CompanyData> LoadAllCompanies()
    {
        List<CompanyData> companies = new List<CompanyData>();
        
        if (!File.Exists(dbPath))
        {
            Debug.LogError($"Database not found at: {dbPath}");
            return companies;
        }
        
        string connectionString = $"URI=file:{dbPath}";
        
        using (IDbConnection dbConnection = new SqliteConnection(connectionString))
        {
            dbConnection.Open();
            
            using (IDbCommand dbCmd = dbConnection.CreateCommand())
            {
                dbCmd.CommandText = "SELECT * FROM Companies ORDER BY ID";
                
                using (IDataReader reader = dbCmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        CompanyData company = new CompanyData
                        {
                            ID = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            ShortName = reader.IsDBNull(2) ? "" : reader.GetString(2),
                            Type = reader.GetString(3),
                            Category = reader.IsDBNull(4) ? "" : reader.GetString(4),
                            ParentID = reader.IsDBNull(5) ? 0 : reader.GetInt32(5),
                            Description = reader.IsDBNull(6) ? "" : reader.GetString(6),
                            ColorHex = reader.IsDBNull(7) ? "#FFFFFF" : reader.GetString(7)
                        };
                        
                        companies.Add(company);
                    }
                }
            }
        }
        
        Debug.Log($"Loaded {companies.Count} companies from database");
        return companies;
    }
}
