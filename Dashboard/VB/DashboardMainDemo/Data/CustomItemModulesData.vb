Imports System.Collections.Generic

Namespace DashboardMainDemo

    Public Class CustomItemModulesData

        Const trillionMultiplier As Long = 1000000000000

        Const totalExportUSA As Decimal = 2.377D

        Const totalExportGermany As Decimal = 2.004D

        Const totalExportFrance As Decimal = 0.969D

        Const totalExportItaly As Decimal = 0.6873D

        Const totalExportUK As Decimal = 0.9019D

        Const totalExportCanada As Decimal = 0.6188D

        Const totalExportChina As Decimal = 2.49D

        Const totalExportAustralia As Decimal = 0.4046D

        Const totalExportMexico As Decimal = 0.49159D

        Const totalExportJapan As Decimal = 1.084D

        Const totalExportBrazil As Decimal = 0.2914D

        Public Shared Function GetExportData() As List(Of Export)
            Return New List(Of Export)() From {New Export("United States", "Canada", totalExportUSA, 0.17D), New Export("United States", "Mexico", totalExportUSA, 0.16D), New Export("United States", "China", totalExportUSA, 0.07D), New Export("United States", "Japan", totalExportUSA, 0.05D), New Export("Germany", "United States", totalExportGermany, 0.09D), New Export("Germany", "France", totalExportGermany, 0.08D), New Export("Germany", "China", totalExportGermany, 0.07D), New Export("Germany", "Netherlands", totalExportGermany, 0.06D), New Export("Germany", "United Kingdom", totalExportGermany, 0.06D), New Export("Germany", "Italy", totalExportGermany, 0.05D), New Export("Germany", "Poland", totalExportGermany, 0.05D), New Export("Germany", "Austria", totalExportGermany, 0.05D), New Export("France", "Germany", totalExportFrance, 0.14D), New Export("France", "United States", totalExportFrance, 0.08D), New Export("France", "Italy", totalExportFrance, 0.07D), New Export("France", "Spain", totalExportFrance, 0.07D), New Export("France", "Belgium", totalExportFrance, 0.07D), New Export("France", "United Kingdom", totalExportFrance, 0.07D), New Export("Italy", "Germany", totalExportItaly, 0.12D), New Export("Italy", "France", totalExportItaly, 0.11D), New Export("Italy", "United States", totalExportItaly, 0.10D), New Export("Italy", "United Kingdom", totalExportItaly, 0.05D), New Export("Italy", "Spain", totalExportItaly, 0.05D), New Export("Italy", "Switzerland", totalExportItaly, 0.05D), New Export("United Kingdom", "United States", totalExportUK, 0.15D), New Export("United Kingdom", "Germany", totalExportUK, 0.10D), New Export("United Kingdom", "China", totalExportUK, 0.07D), New Export("United Kingdom", "Netherlands", totalExportUK, 0.07D), New Export("United Kingdom", "France", totalExportUK, 0.07D), New Export("United Kingdom", "Ireland", totalExportUK, 0.06D), New Export("Canada", "United States", totalExportCanada, 0.73D), New Export("China", "United States", totalExportChina, 0.17D), New Export("China", "Hong Kong", totalExportChina, 0.10D), New Export("China", "Japan", totalExportChina, 0.06D), New Export("Australia", "China", totalExportAustralia, 0.39D), New Export("Australia", "Japan", totalExportAustralia, 0.15D), New Export("Australia", "South Korea", totalExportAustralia, 0.07D), New Export("Australia", "India", totalExportAustralia, 0.05D), New Export("Mexico", "United States", totalExportMexico, 0.75D), New Export("Japan", "United States", totalExportJapan, 0.19D), New Export("Japan", "China", totalExportJapan, 0.18D), New Export("Japan", "South Korea", totalExportJapan, 0.06D), New Export("Japan", "Taiwan", totalExportJapan, 0.06D), New Export("Brazil", "China", totalExportBrazil, 0.28D), New Export("Brazil", "United States", totalExportBrazil, 0.13D)}
        End Function

        Public Shared Function GetContinentData() As List(Of CountryInformation)
            Return New List(Of CountryInformation)() From {New CountryInformation("North America", "United States", "Washington", 38.8951, -77.0364), New CountryInformation("North America", "Canada", "Ottawa", 45.424721, -75.695000), New CountryInformation("North America", "Mexico", "Mexico City", 19.432608, -99.133209), New CountryInformation("Asia", "China", "Beijing", 39.916668, 116.383331), New CountryInformation("Asia", "Hong Kong", "Hong Kong", 22.302711, 114.177216), New CountryInformation("Asia", "Japan", "Tokyo", 35.652832, 139.839478), New CountryInformation("Asia", "South Korea", "Seoul", 37.532600, 127.024612), New CountryInformation("Asia", "Taiwan", "Taipei", 25.033964, 121.564468), New CountryInformation("Asia", "India", "New Delhi", 28.644800, 77.216721), New CountryInformation("South America", "Brazil", "Brasilia", -15.793889, -47.882778), New CountryInformation("Australia", "Australia", "Canberra", -35.282001, 149.128998), New CountryInformation("Europe", "Netherlands", "Amsterdam", 52.377956, 4.897070), New CountryInformation("Europe", "Germany", "Berlin", 52.520008, 13.381777), New CountryInformation("Europe", "United Kingdom", "London", 51.509865, -0.118092), New CountryInformation("Europe", "Italy", "Rome", 41.902782, 12.496366), New CountryInformation("Europe", "France", "Paris", 48.864716, 2.349014), New CountryInformation("Europe", "Spain", "Madrid", 40.416775, -3.703790), New CountryInformation("Europe", "Poland", "Warsaw ", 52.237049, 21.017532), New CountryInformation("Europe", "Austria", "Vienna", 48.210033, 16.363449), New CountryInformation("Europe", "Belgium", "Brussels", 50.8505, 4.3488), New CountryInformation("Europe", "Ireland", "Dublin", 53.350140, -6.266155)}
        End Function

        Public Class Export

            Public Property Exporter As String

            Public Property Importer As String

            Public Property Sum As Decimal

            Public Sub New(ByVal exporter As String, ByVal importer As String, ByVal exporterTotalExportValue As Decimal, ByVal shareOfExports As Decimal)
                Me.Exporter = exporter
                Me.Importer = importer
                Sum = exporterTotalExportValue * trillionMultiplier * shareOfExports
            End Sub
        End Class

        Public Class CountryInformation

            Public Property Country As String

            Public Property Continent As String

            Public Property Capital As String

            Public Property CapitalLocation As GeoLocation

            Public Class GeoLocation

                Public Property Latitude As Double

                Public Property Longitude As Double

                Public Sub New(ByVal latitude As Double, ByVal longitude As Double)
                    Me.Latitude = latitude
                    Me.Longitude = longitude
                End Sub
            End Class

            Public Sub New(ByVal continent As String, ByVal country As String, ByVal capital As String, ByVal capitalLatitude As Double, ByVal capitalLongitude As Double)
                Me.Country = country
                Me.Continent = continent
                Me.Capital = capital
                CapitalLocation = New GeoLocation(capitalLatitude, capitalLongitude)
            End Sub
        End Class
    End Class
End Namespace
