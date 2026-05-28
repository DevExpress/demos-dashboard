Imports System
Imports System.Collections.Generic
Imports System.Configuration
Imports System.Linq
Imports System.Web
Imports System.Web.SessionState
Imports DevExpress.DashboardCommon
Imports DevExpress.DashboardWeb
Imports DevExpress.DataAccess.ConnectionParameters
Imports DevExpress.DataAccess.Json
Imports DevExpress.DataAccess.Web

Public Class SessionConnectionStringsStorage
    Implements IDataSourceWizardConnectionStringsStorage

    Private Const ConnectionStringStorageKey As String = "ConnectionStringStorage"


    Private Shared instance_Renamed As SessionConnectionStringsStorage = Nothing

    Public Shared ReadOnly Property Instance() As SessionConnectionStringsStorage
        Get
            If instance_Renamed Is Nothing Then
                instance_Renamed = New SessionConnectionStringsStorage()
            End If
            Return instance_Renamed
        End Get
    End Property

    Private ReadOnly Property Storage() As Dictionary(Of String, DataConnectionParametersBase)
        Get
            Dim session As HttpSessionState = HttpContext.Current.Session
            If session IsNot Nothing Then

                Dim storage_Renamed As Dictionary(Of String, DataConnectionParametersBase) = TryCast(session(ConnectionStringStorageKey), Dictionary(Of String, DataConnectionParametersBase))
                If storage_Renamed Is Nothing Then
                    storage_Renamed = CreateNewStorage()
                    session(ConnectionStringStorageKey) = storage_Renamed
                    Return storage_Renamed
                End If
                Return storage_Renamed
            End If
            Throw New Exception()
        End Get
    End Property


    Private Function CreateNewStorage() As Dictionary(Of String, DataConnectionParametersBase)
        Dim dictionary = New Dictionary(Of String, DataConnectionParametersBase)()
        For Each connectionStringSettings As ConnectionStringSettings In ConfigurationManager.ConnectionStrings
            Dim connectionString = connectionStringSettings.ConnectionString
            dictionary.Add(connectionStringSettings.Name, New CustomStringConnectionParameters(connectionString))
        Next connectionStringSettings
        dictionary.Add("Products (JSON)", New JsonSourceConnectionParameters() With {.JsonSource = New UriJsonSource(New Uri(System.Web.Hosting.HostingEnvironment.MapPath("~/Content/nwind.json")))})
        Return dictionary
    End Function

    Private Function IDataSourceWizardConnectionStringsProvider_GetConnectionDescriptions() As Dictionary(Of String, String) Implements IDataSourceWizardConnectionStringsProvider.GetConnectionDescriptions
        Return Storage.Keys.ToDictionary(Function(key) key, Function(value) value)
    End Function

    Private Function IDataSourceWizardConnectionStringsProvider_GetDataConnectionParameters(ByVal name As String) As DataConnectionParametersBase Implements IDataSourceWizardConnectionStringsProvider.GetDataConnectionParameters
        Return Storage(name)
    End Function

    Private Sub IDataSourceWizardConnectionStringsStorage_SaveDataConnectionParameters(ByVal name As String, ByVal connectionParameters As DataConnectionParametersBase, ByVal saveCredentials As Boolean) Implements IDataSourceWizardConnectionStringsStorage.SaveDataConnectionParameters
        Storage(name) = connectionParameters
    End Sub
End Class
