Imports System
Imports System.Collections.Generic
Imports System.Data
Imports System.Linq
Imports DevExpress.Data.Utils

Namespace DashboardMainDemo

    Public Class WebsiteStatisticsDataGenerator

        Public Class WebsiteStatisticsItem

            Public Property Count As Integer

            ' VB conversion
            Private _date As Date

            Public Property [Date] As Date
                Get
                    Return _date
                End Get

                Set(ByVal value As Date)
                    _date = value
                End Set
            End Property

            '
            Public Property TrafficSource As String

            Public Property TrafficSourceDetails As String

            Public Property Browser As String

            Public Property BrowserDetails As String
        End Class

        Friend Interface IChanceInterval

            Property Chance As Double

        End Interface

        Private Class DataPairElement
            Implements IChanceInterval

            Public Property Data As String

            Public Property DataDetails As String

            Public Property ChanceProp As Double

            Private Property Chance As Double Implements IChanceInterval.Chance
                Get
                    Return ChanceProp
                End Get

                Set(ByVal value As Double)
                    ChanceProp = value
                End Set
            End Property
        End Class

        Private Class UserDataElement
            Implements IChanceInterval

            Public Property UserId As String

            Public Property ChanceProp As Double

            Private Property Chance As Double Implements IChanceInterval.Chance
                Get
                    Return ChanceProp
                End Get

                Set(ByVal value As Double)
                    ChanceProp = value
                End Set
            End Property
        End Class

        Private ReadOnly rand As NonCryptographicRandom = NonCryptographicRandom.Default

        Private ReadOnly items As List(Of WebsiteStatisticsItem) = New List(Of WebsiteStatisticsItem)()

        Public ReadOnly Property WebsiteStatistics As IEnumerable(Of WebsiteStatisticsItem)
            Get
                Return items
            End Get
        End Property

        Public Sub New()
            InitializeData()
        End Sub

        Private Sub InitializeData()
            Dim dataTrafficSourceList As IList(Of DataPairElement) = GetTrafficSourceData()
            Dim browsersDataList As IList(Of DataPairElement) = GetBrowserData()
            Dim usersDataList As IList(Of UserDataElement) = GetUsersData(10000)
            Dim currentDate As Date = Date.Today.AddYears(-1)
            Dim endDate As Date = Date.Today.AddDays(-1)
            While currentDate < endDate
                Dim monthModifier As Double = 1 + 0.03 * Math.Abs(currentDate.Month - 6)
                Dim baseCount As Integer = rand.Next(100000, 150000)
                For Each browserData As DataPairElement In browsersDataList
                    For Each trafficData As DataPairElement In dataTrafficSourceList
                        Dim item As WebsiteStatisticsItem = New WebsiteStatisticsItem()
                        item.Count = Convert.ToInt32(baseCount * (browserData.ChanceProp / 100) * (trafficData.ChanceProp / 100) * monthModifier)
                        item.Date = currentDate
                        item.TrafficSource = trafficData.Data
                        item.TrafficSourceDetails = trafficData.DataDetails
                        item.Browser = browserData.Data
                        item.BrowserDetails = browserData.DataDetails
                        items.Add(item)
                    Next
                Next

                currentDate = currentDate.AddMonths(1)
            End While
        End Sub

        Private Function GetUsersData(ByVal count As Integer) As IList(Of UserDataElement)
            Dim result As IList(Of UserDataElement) = Enumerable.Range(0, count).[Select](Function(i) New UserDataElement() With {.UserId = Guid.NewGuid().ToString(), .ChanceProp = rand.Next(1, 3)}).ToList()
            InitChance(result.Cast(Of IChanceInterval)().ToList())
            Return result
        End Function

        Private Function GetBrowserData() As IList(Of DataPairElement)
            Dim result As IList(Of DataPairElement) = New List(Of DataPairElement)()
            result.Add(New DataPairElement() With {.ChanceProp = 2.37, .Data = "IE", .DataDetails = "11"})
            result.Add(New DataPairElement() With {.ChanceProp = 0.23, .Data = "IE", .DataDetails = "Others"})
            result.Add(New DataPairElement() With {.ChanceProp = 3.5, .Data = "Edge", .DataDetails = "Latest"})
            result.Add(New DataPairElement() With {.ChanceProp = 4.41, .Data = "Chrome", .DataDetails = "Latest"})
            result.Add(New DataPairElement() With {.ChanceProp = 59.19, .Data = "Chrome", .DataDetails = "Others"})
            result.Add(New DataPairElement() With {.ChanceProp = 6.41, .Data = "Firefox", .DataDetails = "Latest"})
            result.Add(New DataPairElement() With {.ChanceProp = 14.2, .Data = "Safari", .DataDetails = "Latest"})
            result.Add(New DataPairElement() With {.ChanceProp = 3.23, .Data = "UC", .DataDetails = "Latest"})
            result.Add(New DataPairElement() With {.ChanceProp = 3.65, .Data = "Opera", .DataDetails = "Latest"})
            result.Add(New DataPairElement() With {.ChanceProp = 2.81, .Data = "Unknown", .DataDetails = "Unknown"})
            InitChance(result.Cast(Of IChanceInterval)().ToList())
            Return result
        End Function

        Private Function GetTrafficSourceData() As IList(Of DataPairElement)
            Dim result As IList(Of DataPairElement) = New List(Of DataPairElement)()
            result.Add(New DataPairElement() With {.ChanceProp = 51.0, .Data = "Direct", .DataDetails = "Direct"})
            result.Add(New DataPairElement() With {.ChanceProp = 24.0, .Data = "Referring Site", .DataDetails = "Facebook"})
            result.Add(New DataPairElement() With {.ChanceProp = 02.0, .Data = "Referring Site", .DataDetails = "Google Ads"})
            result.Add(New DataPairElement() With {.ChanceProp = 05.0, .Data = "Referring Site", .DataDetails = "Reddit"})
            result.Add(New DataPairElement() With {.ChanceProp = 13.3, .Data = "Referring Site", .DataDetails = "Twitter"})
            result.Add(New DataPairElement() With {.ChanceProp = 02.3, .Data = "Referring Site", .DataDetails = "LinkedIn"})
            result.Add(New DataPairElement() With {.ChanceProp = 03.3, .Data = "Search Engine", .DataDetails = "Bing"})
            result.Add(New DataPairElement() With {.ChanceProp = 10.3, .Data = "Search Engine", .DataDetails = "Google"})
            result.Add(New DataPairElement() With {.ChanceProp = 02.3, .Data = "Search Engine", .DataDetails = "Yahoo"})
            InitChance(result.Cast(Of IChanceInterval)().ToList())
            Return result
        End Function

        Private Sub InitChance(ByVal dataList As IList(Of IChanceInterval))
            Dim sum As Double = dataList.Sum(Function(d) d.Chance)
            For Each data As IChanceInterval In dataList
                data.Chance = 100 * data.Chance / sum
            Next
        End Sub
    End Class
End Namespace
