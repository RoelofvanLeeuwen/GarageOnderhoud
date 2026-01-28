# Feature Specification: Car Maintenance Registration

**Feature Branch**: `1-car-maintenance-registration`  
**Created**: 2026-01-25  
**Status**: Draft  
**Input**: User description: "Als gebruiker wil in het onderhoud van een auto registreren. Wanneer ik het kenteken invoer, moet het systeem actief zoeken naar het kenteken en voorstellen. Als niets is gevonden, wil ik het kenteken, merk model, bouwjaar invullen als ook de eigenaargegevens als Naam, woonplaats en telefoonnummer. Als er oud onderhoud is, wil ik daarvan de headlines zien. Daarna vul ik een nieuwe headline in met daaronder een omschrijving van de werkzaamheden en gebruikt materiaal. Op deze manier kan ik eenvoudig onderhoud aan nieuwe of bestaande autos's toevoegen. ALs het gelukt is wil ik een melding dat het gelukt is."

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Register Maintenance for Existing Car (Priority: P1)

Als gebruiker wil ik onderhoud registreren voor een auto die al in het systeem staat, zodat ik snel de onderhoudsgeschiedenis kan bijwerken.

**Why this priority**: Dit is de meest voorkomende use case - onderhoud toevoegen aan bestaande auto's. Levert directe waarde voor dagelijks gebruik.

**Independent Test**: Kan volledig getest worden door een bestaande auto op te zoeken via kenteken en nieuwe onderhoudsrecord toe te voegen. Levert waarde door historietracking.

**Acceptance Scenarios**:

1. **Given** een auto met kenteken "AB-123-CD" bestaat in het systeem met 2 eerdere onderhoudsrecords, **When** gebruiker typt "AB" in het kentekenzoekfield, **Then** systeem toont "AB-123-CD" als suggestie
2. **Given** gebruiker heeft auto "AB-123-CD" geselecteerd, **When** pagina laadt, **Then** systeem toont de 2 eerdere onderhoud headlines (bijv. "APK keuring 2024", "Remblokken vervangen")
3. **Given** gebruiker ziet de onderhoudshistorie, **When** gebruiker vult nieuwe headline "Olie verversen" in met omschrijving "5L motorolie vervangen, oliefilter vervangen" en materiaal "Shell Helix 5W-30, Mann oliefilter", **Then** systeem slaat onderhoud op en toont success melding "Onderhoud succesvol geregistreerd"
4. **Given** nieuw onderhoud is opgeslagen, **When** gebruiker opnieuw deze auto opzoekt, **Then** systeem toont nu 3 onderhoudsrecords inclusief de nieuwe "Olie verversen"

---

### User Story 2 - Register Maintenance for New Car (Priority: P2)

Als gebruiker wil ik onderhoud registreren voor een auto die nog niet in het systeem staat, zodat ik ook nieuwe klanten kan bedienen.

**Why this priority**: Noodzakelijk voor groei en nieuwe klanten, maar minder frequent dan P1. Auto hoeft maar 1x aangemaakt te worden.

**Independent Test**: Kan volledig getest worden door een niet-bestaand kenteken in te voeren, auto + eigenaar gegevens in te vullen, en eerste onderhoud toe te voegen. Levert waarde door nieuwe klanten te kunnen registreren.

**Acceptance Scenarios**:

1. **Given** geen auto met kenteken "XY-999-ZZ" bestaat in systeem, **When** gebruiker typt "XY-999-ZZ" in zoekfield, **Then** systeem toont "Geen resultaten gevonden" en toont formulier voor nieuwe auto
2. **Given** formulier voor nieuwe auto is getoond, **When** gebruiker vult kenteken "XY-999-ZZ", merk "Toyota", model "Corolla", bouwjaar "2020", naam eigenaar "Jan Jansen", woonplaats "Amsterdam", telefoonnummer "0612345678" in, **Then** systeem valideert invoer en maakt auto + eigenaar aan
3. **Given** nieuwe auto is aangemaakt, **When** gebruiker vult eerste onderhoud in met headline "Eerste inspectie" en omschrijving "Remmen gecontroleerd, banden gecheckt", **Then** systeem slaat onderhoud op en toont success melding
4. **Given** auto + eerste onderhoud zijn opgeslagen, **When** gebruiker zoekt opnieuw naar "XY-999-ZZ", **Then** systeem vindt de auto en toont de 1 onderhoudsrecord

---

### User Story 3 - License Plate Autocomplete (Priority: P1)

Als gebruiker wil ik dat het systeem actief kentekens suggereert tijdens het typen, zodat ik snel de juiste auto kan vinden zonder volledig kenteken in te typen.

**Why this priority**: Core UX feature die efficiency drastisch verhoogt. Voorkomt typfouten en versnelt workflow.

**Independent Test**: Kan getest worden door een paar kentekens in systeem te hebben en te verifiëren dat suggesties realtime verschijnen tijdens typen.

**Acceptance Scenarios**:

1. **Given** systeem heeft auto's met kentekens "AB-123-CD", "AB-456-EF", "CD-789-GH", **When** gebruiker typt "AB" in zoekfield, **Then** systeem toont suggesties "AB-123-CD" en "AB-456-EF" (maar niet "CD-789-GH")
2. **Given** suggesties "AB-123-CD" en "AB-456-EF" worden getoond, **When** gebruiker typt verder "AB-4", **Then** systeem filtert en toont alleen "AB-456-EF"
3. **Given** suggestie "AB-456-EF" wordt getoond, **When** gebruiker klikt op suggestie, **Then** systeem vult kenteken in en laadt auto details + onderhoudshistorie
4. **Given** gebruiker typt "ZZ-999-ZZ" (niet bestaand), **When** geen matches gevonden, **Then** systeem toont "Geen resultaten gevonden" na 300ms debounce

---

### Edge Cases

- **Wat gebeurt er wanneer** gebruiker tijdens het typen snel van mening verandert en het zoekfield leeg maakt? → Suggesties verdwijnen, formulier reset
- **Wat gebeurt er wanneer** gebruiker kenteken invoert met of zonder streepjes (bijv. "AB-123-C" vs "AB123C")? → Systeem normaliseert beide naar "AB123C" voor zoeken, toont resultaat met streepjes "AB-123-C"
- **Wat gebeurt er wanneer** kenteken al bestaat tijdens het aanmaken van nieuwe auto? → Systeem toont error "Kenteken bestaat al in systeem"
- **Wat gebeurt er wanneer** gebruiker verplichte velden leeg laat (bijv. geen headline invult)? → Systeem toont validatie error "Headline is verplicht"
- **Wat gebeurt er wanneer** database niet bereikbaar is tijdens opslaan? → Systeem toont gebruiksvriendelijke error "Kon niet opslaan, probeer opnieuw"
- **Wat gebeurt er wanneer** gebruiker zeer lange tekst invoert in omschrijving (10.000+ karakters)? → Systeem accepteert (geen hard limit) maar kan max length instellen indien nodig
- **Wat gebeurt er wanneer** meerdere gebruikers tegelijk hetzelfde kenteken opzoeken? → Geen conflict, read-only operatie

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: Systeem MOET realtime zoeken naar kentekens ondersteunen met minimaal 300ms debounce
- **FR-002**: Systeem MOET autocomplete suggesties tonen op basis van gedeeltelijke kenteken matches (starts-with matching)
- **FR-003**: Systeem MOET bij bestaande auto de volledige onderhoudsgeschiedenis tonen (alleen headlines, niet volledige omschrijving)
- **FR-004**: Systeem MOET bij niet-gevonden kenteken een "Geen resultaten gevonden" bericht tonen EN een formulier voor nieuwe auto registratie
- **FR-004a**: Systeem MOET kentekens ZONDER streepjes opslaan in database (normalisatie: "AB-123-C" → "AB123C")
- **FR-004b**: Systeem MOET kenteken zoek-input normaliseren (streepjes verwijderen) voordat database query uitgevoerd wordt
- **FR-004c**: Systeem MOET kentekens MET streepjes tonen volgens Nederlandse standaarden (bijv. "AB-123-C", "12-AB-34")
- **FR-005**: Systeem MOET volgende velden opslaan voor nieuwe auto: kenteken, merk, model, bouwjaar
- **FR-006**: Systeem MOET volgende velden opslaan voor eigenaar: naam, woonplaats, telefoonnummer (E.164 international format: +[country code][number], e.g., +31612345678)
- **FR-007**: Systeem MOET volgende velden opslaan voor onderhoud: headline, omschrijving werkzaamheden, gebruikt materiaal, datum
- **FR-008**: Systeem MOET na succesvol opslaan een bevestigingsmelding tonen "Onderhoud succesvol geregistreerd"
- **FR-009**: Systeem MOET valideren dat kenteken uniek is bij het aanmaken van nieuwe auto
- **FR-010**: Systeem MOET valideren dat headline verplicht is voor onderhoud
- **FR-011**: Systeem MOET foutmeldingen gebruiksvriendelijk tonen in de UI
- **FR-012**: Systeem MOET datum van onderhoud automatisch registreren met dag-precisie (date only, no time component)

### Key Entities

- **Car (Voertuig)**: Representeert een auto met kenteken (uniek, opgeslagen ZONDER streepjes, bijv. "AB123C"), merk, model, bouwjaar. Heeft relatie naar Owner (many-to-1, meerdere auto's kunnen dezelfde eigenaar hebben) en MaintenanceRecords (1-to-many)
- **Owner (Eigenaar)**: Representeert eigenaar met naam, woonplaats, telefoonnummer (E.164 format validation). Heeft relatie naar Cars (1-to-many, één eigenaar kan meerdere auto's hebben)
- **MaintenanceRecord (OnderhoudsRecord)**: Representeert onderhoud met headline, workDescription (omschrijving werkzaamheden), materialsUsed (gebruikt materiaal), datum (date only, day precision). Heeft relatie naar Car (many-to-1)

## Clarifications

### Session 2026-01-25

- Q: Should an owner be able to have multiple cars in the system? → A: Yes, one owner can have multiple cars (1-to-many relationship, OwnerId FK in Vehicle table)
- Q: If the same owner name appears for different cars, should the system create duplicate owner records or link to the same owner? → A: Link to same owner (reuse Owner entity)
- Q: What level of timestamp precision is needed for maintenance records? → A: Date only (day precision)
- Q: What phone number format validation should be applied to owner phone numbers? → A: E.164 international format required
- Q: What should happen when a license plate search finds no results? → A: Show "No results found" message and display form for new car registration
- **License Plate Formatting Rules**: Store WITHOUT dashes in database (e.g., "AB123C"), search/normalize input WITHOUT dashes, display WITH dashes following Dutch standards (e.g., "AB-123-C")

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: Gebruiker kan bestaande auto vinden binnen 3 seconden na beginnen typen van kenteken (autocomplete werkt snel)
- **SC-002**: Gebruiker kan nieuwe auto + eigenaar + eerste onderhoud registreren binnen 2 minuten
- **SC-003**: Systeem toont onderhoudsgeschiedenis van bestaande auto binnen 1 seconde na selectie
- **SC-004**: 100% van onderhoudsregistraties worden correct opgeslagen met alle verplichte velden
- **SC-005**: Gebruiker ontvangt duidelijke feedback bij zowel succes als fout scenario's (geen verwarring)
- **SC-006**: Kenteken duplicaten worden 100% van de tijd voorkomen (unieke constraint werkt)
