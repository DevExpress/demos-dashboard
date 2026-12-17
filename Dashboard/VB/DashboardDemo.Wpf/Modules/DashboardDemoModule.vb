Imports System.Data
Imports DevExpress.DashboardCommon
Imports DevExpress.Internal
Imports DevExpress.Mvvm.Native
Imports DevExpress.Xpf.DemoBase

Namespace DashboardDemo
    Public Class DashboardDemoModule
        Inherits DemoModule
    End Class

    Public Module DemoUtils
        Public Sub PatchDataSourceConnectionParameters(parameters As ExcelDataSourceConnectionParameters)
            parameters.Do(Sub(x) x.FileName = DataDirectoryHelper.GetFile(x.FileName.Replace("|DataDirectory|", String.Empty), DataDirectoryHelper.DataFolderName))
        End Sub
        Public Sub PatchDataSourceConnectionParameters(parameters As ExtractDataSourceConnectionParameters)
            parameters.Do(Sub(x) x.FileName = DataDirectoryHelper.GetFile(x.FileName, DataDirectoryHelper.DataFolderName))
        End Sub
        Public Function LoadData(fileName As String) As DataSet
            Dim path = DataDirectoryHelper.GetFile($"{fileName}.xml", DataDirectoryHelper.DataFolderName)
            Dim ds As DataSet = New DataSet()
            ds.ReadXml(path, XmlReadMode.ReadSchema)
            Return ds
        End Function
    End Module
End Namespace
