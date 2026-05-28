Imports System.Data
Imports System.IO
Imports System.Windows.Forms
Imports DevExpress.Data.Utils
Imports DevExpress.Internal

Namespace DashboardMainDemo

    Public Module DataLoader

        Private Function GetRelativePath(ByVal name As String) As String
            Return DevAVDataDirectoryHelper.GetFile(name)
        End Function

        Private Function GetDirectoryRelativePath(ByVal directoryName As String) As String
            Dim startUpDir As String = Path.GetFullPath(Application.StartupPath)
            Dim currentDir As String = Path.GetFullPath(SafeEnvironment.CurrentDirectory)
            Return If(FindDataDir(startUpDir, directoryName), If(FindDataDir(currentDir, directoryName), String.Empty))
        End Function

        Private Function FindDataDir(ByVal root As String, ByVal directoryName As String) As String
            For i As Integer = 0 To 10
                Try
                    Dim relativePath As String = Path.GetFullPath(Path.Combine(root, "Data", directoryName))
                    If Directory.Exists(relativePath) Then Return relativePath
                Catch
                End Try

                root += "\.."
            Next

            Return Nothing
        End Function

        Private Function LoadData(ByVal fileName As String) As DataSet
            Dim path As String = GetRelativePath(String.Format("{0}.xml", fileName))
            Dim ds As DataSet = New DataSet()
            ds.ReadXml(path, XmlReadMode.ReadSchema)
            Return ds
        End Function

        Public Function LoadSales() As DataSet
            Return LoadData("DashboardSales")
        End Function

        Public Function LoadEmployees() As DataSet
            Return LoadData("DashboardEmployeesAndDepartments")
        End Function

        Public Function LoadCustomerSupport() As DataSet
            Return LoadData("DashboardCustomerSupport")
        End Function

        Public Function LoadRevenueByIndustry() As DataSet
            Return LoadData("DashboardRevenueByIndustry")
        End Function

        Public Function LoadEuroEnergyStatistics() As DataSet
            Return LoadData("DashboardEnergyStatictics")
        End Function

        Public Function LoadEnergyConsumptionTotal() As DataSet
            Return LoadData("DashboardEnergyConsumptionTotal")
        End Function

        Public Function LoadEnergyConsumptionBySector() As DataSet
            Return LoadData("DashboardEnergyConsumptionBySector")
        End Function

        Public Function GetImagesFolder() As String
            Return GetDirectoryRelativePath("ProductDetailsImages")
        End Function
    End Module
End Namespace
