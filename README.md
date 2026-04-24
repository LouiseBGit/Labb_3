BESKRIVNING
REST-API i ASP.NET Core Web API och med Entity Framework Core. Lokal databas och swagger för att testa.

INNEHÅLL:
-Personer
-Intressen
-Koppling mellan Person och Intressen
-Länkar kopplade till Person och Intressen

Person
-Id
-Name
-PhoneNumber

Interest
-Id
-Title
-Description

PersonInterest -kopplingstabell
-PersonId
-InterestId

Link
-Id
-URL
-PersonId
-InterestId

API Endpoints

Hämta alla personer:
GET/api/person
Skapa person:
POST/api/person
{
  "name": "",
  "phoneNumber": ""
}

Hämta alla intressen:
GET/api/interest
Skapa intressen:
POST/api/interest
{
  "title": "",
  "description": ""
}

Koppla person till intresse:
POST/api/person/{personId}/interests/{interestId}
Hämta intresse för en viss person:
GET/api/person/{personId}/interests 

Skapa en länk:
POST/api/link
{
  "url": "",
  "personId": "",
  "interestId": ""
}
Hämta en persons länkar:
GET/api/link/person/{personId}

MAPPSTRUKTUR:
Controllers/
  PersonController
  InterestController
  LinkController
Models/
  Person
  Interest
  PersonInterest
  Link
Data/
  AppDbContext
Migration/

FUNKTIONALITET:
-Hämta alla personer i systemet
-Hämta alla intressen kopplade till en specifik person
-Hämta alla länkar kopplade till en specifik person
-Koppla en person till ett nytt intresse
-Lägga till nya länkar för en specifik person och ett specifikt intresse
  
