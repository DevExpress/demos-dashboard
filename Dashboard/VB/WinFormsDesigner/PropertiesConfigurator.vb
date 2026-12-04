Imports System.ComponentModel
Imports System.Globalization
Imports System.IO
Imports System.Xml.Linq
Imports DevExpress.Data.Utils
Imports DevExpress.Utils

Namespace WinFormsDesigner

    Public Module PropertiesConfigurator

        Const name As String = "DashboardDesignerDemo"

        Const companyName As String = "DevExpress"

        Const folderName As String = companyName & "\" & name

        Const propertyName As String = "NeverShowDemoDetailsDialog"

        Const fileName As String = name & ".config"

        Private filePath As String

        Private neverShowDemoDetailsDialogField As Boolean

        Public Property NeverShowDemoDetailsDialog As Boolean
            Get
                Return neverShowDemoDetailsDialogField
            End Get

            Set(ByVal value As Boolean)
                neverShowDemoDetailsDialogField = value
            End Set
        End Property

        Sub New()
            Try
                filePath = Path.Combine(SafeEnvironment.LocalApplicationData, folderName, fileName)
            Catch
                filePath = Nothing
            End Try
        End Sub

        Public Sub Save()
            If String.IsNullOrEmpty(filePath) Then Return
            Dim directoryPath As String = Path.GetDirectoryName(filePath)
            If Not Directory.Exists(directoryPath) Then Directory.CreateDirectory(directoryPath)
            Using stream As Stream = New FileStream(filePath, FileMode.Create, FileAccess.Write)
                Dim rootElement As XElement = New XElement(name)
                rootElement.Add(New XAttribute(propertyName, NeverShowDemoDetailsDialog))
                Dim document As XDocument = New XDocument(rootElement)
                document.Save(stream)
            End Using
        End Sub

        Public Sub Load()
            If Not File.Exists(filePath) Then Return
            Using stream As Stream = New FileStream(filePath, FileMode.Open, FileAccess.Read)
                Dim rootElement As XElement = SafeXml.CreateXDocument(stream).Root
                Dim attribute As XAttribute = rootElement.Attribute(propertyName)
                Dim propertyAttr As String = If(attribute Is Nothing, Nothing, attribute.Value)
                NeverShowDemoDetailsDialog = If(String.IsNullOrEmpty(propertyAttr), True, FromString(Of Boolean)(propertyAttr))
            End Using
        End Sub

        Private Function FromString(Of T)(ByVal str As String) As T
            Dim converter As TypeConverter = TypeDescriptor.GetConverter(GetType(T))
            Try
                Return CType(converter.ConvertFrom(Nothing, CultureInfo.InvariantCulture, str), T)
            Catch
                Return Nothing
            End Try
        End Function
    End Module
End Namespace
