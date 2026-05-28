using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.SessionState;
using DevExpress.DashboardCommon;
using DevExpress.DashboardWeb;
using DevExpress.DataAccess.ConnectionParameters;
using DevExpress.DataAccess.Json;
using DevExpress.DataAccess.Web;

public class SessionConnectionStringsStorage : IDataSourceWizardConnectionStringsStorage {

    const string ConnectionStringStorageKey = "ConnectionStringStorage";

    private static SessionConnectionStringsStorage instance = null;

    public static SessionConnectionStringsStorage Instance {
        get {
            if(instance == null) {
                instance = new SessionConnectionStringsStorage();
            }
            return instance;
        }
    }

    Dictionary<string, DataConnectionParametersBase> Storage {
        get {
            HttpSessionState session = HttpContext.Current.Session;
            if(session != null) {
                Dictionary<string, DataConnectionParametersBase> storage = session[ConnectionStringStorageKey] as Dictionary<string, DataConnectionParametersBase>;
                if(storage == null) {
                    storage = CreateNewStorage();
                    session[ConnectionStringStorageKey] = storage;
                    return storage;
                }
                return storage;
            }
            throw new Exception();
        }
    }


    Dictionary<string, DataConnectionParametersBase> CreateNewStorage() {
        var dictionary = new Dictionary<string, DataConnectionParametersBase>();
        foreach(ConnectionStringSettings connectionStringSettings in ConfigurationManager.ConnectionStrings) {
            var connectionString = connectionStringSettings.ConnectionString;
            dictionary.Add(connectionStringSettings.Name, new CustomStringConnectionParameters(connectionString));
        }
        dictionary.Add("Products (JSON)", new JsonSourceConnectionParameters() {
            
            JsonSource = new UriJsonSource(new Uri(System.Web.Hosting.HostingEnvironment.MapPath("~/Content/nwind.json")))
        });
        return dictionary;
    }

    Dictionary<string, string> IDataSourceWizardConnectionStringsProvider.GetConnectionDescriptions() {
        return Storage.Keys.ToDictionary(key => key, value => value);
    }

    DataConnectionParametersBase IDataSourceWizardConnectionStringsProvider.GetDataConnectionParameters(string name) {
        return Storage[name];
    }

    void IDataSourceWizardConnectionStringsStorage.SaveDataConnectionParameters(string name, DataConnectionParametersBase connectionParameters, bool saveCredentials) {
        Storage[name] = connectionParameters;
    }
}
