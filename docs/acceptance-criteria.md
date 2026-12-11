# Acceptance criteria and definition of done

## 1. Acceptance criteria

### Feature A: Client list and client form

- **Client empty state.** Given zero clients exist, when the user opens the Clients view, then it shows "No client(s) found." with no column headings.
- **Client table.** Given one or more clients exist, when the client list loads via AJAX, then it shows Name (left-aligned), Client code (left-aligned) and No. of linked contacts (integer, centre-aligned), ordered by Name ascending.
- **Form fields and read-only code.** Given the user chooses "New client", when the form opens, then it shows a Name textbox. The Client code textbox is read-only, so the user can't edit it.
- **Code hidden until saved.** Given the client hasn't been saved yet, when the form is shown, then the Client code field is hidden. After the first save, it shows the generated code.
- **Generated code format.** Given a new client is saved, when the system generates the client code, then the code is unique and matches `^[A-Z]{3}[0-9]{3}$` (e.g. FNB001).
- **Name is compulsory.** Given the Name is blank or whitespace only, when the form is submitted, then server-side C# validation blocks the save and shows an error next to the Name field.
- **AJAX save.** Given a valid name, when the user clicks Save, then the client is saved via AJAX, and the generated code is returned and shown. The Contact(s) tab is enabled, and the address changes to the client's edit URL. None of this reloads the page.

### Feature B: Client form, Contact(s) tab

- **Tabs.** Given the user opens a client, when the form renders, then the tabs General and Contact(s) are present, with General selected.
- **Empty state.** Given the client has no linked contacts, when the user opens the Contact(s) tab, then it shows "No contacts found."
- **Linked contacts table.** Given the client has linked contacts, when the tab loads via AJAX, then it shows Full name as "{Surname} {Name}", Email, and an "Unlink" link under no heading. All columns are left-aligned, and rows are ordered by full name ascending.
- **Link.** Given a saved client and a contact that isn't linked to it yet, when the user picks the contact and clicks Link, then the link is saved via AJAX and the contact appears in the list. A contact may be linked to many clients.
- **Unlink.** Given a linked contact, when the user clicks Unlink, then only the link is removed via AJAX. The contact itself is kept, and the list refreshes.

### Feature C: Contact list and contact form

- **Contact empty state.** Given zero contacts exist, when the user opens the Contacts view, then it shows "No contact(s) found." with no column headings.
- **Contact table.** Given one or more contacts exist, when the list loads, then it shows Name, Surname and Email address (all left-aligned) and No. of linked clients (integer, centre-aligned), ordered by "{Surname} {Name}" ascending.
- **Compulsory fields.** Given Name, Surname or Email is empty, when the form is submitted, then C# validation rejects it and shows an error next to each field.
- **Email format and uniqueness.** Given an invalid email (e.g. `user@domain`), or an email any contact already uses (ignoring letter case), when the form is submitted via AJAX, then C# validation rejects it with "Please enter a valid email address." or "This email address is already in use."
- **Tabs.** Given the user opens a contact, when the form renders, then the tabs General (Name, Surname, Email) and Client(s) are present, with General selected.
- **Client(s) tab.** Given the contact has linked clients, when the tab loads, then it shows Client name, Client code and an "Unlink" link under no heading. All columns are left-aligned, and rows are ordered by client name ascending. With no linked clients, it shows "No client(s) found." (see Assumptions).
- **Link and unlink.** Same behaviour as Feature B, from the contact's side. A client may be linked to many contacts.

## 2. Assumptions

These are decisions where the spec is unclear.

- **Client(s) tab empty text.** The spec says "No contact(s) found." here. That looks like a copy-paste error, so the tab shows "No client(s) found." instead.
- **Client code letters.** Only the letters A to Z count, in uppercase. Digits, spaces and punctuation are dropped.
  - Three or more words: the initials of the first three words (First National Bank → FNB).
  - Otherwise: the first three letters (Protea → PRO, Bank Windhoek → BAN).
  - Fewer than three letters: padded with A, B, C… in order (IT → ITA, X → XAB, 123 → ABC).
- **Client code number.** The lowest unused number from 001 for that prefix. If 001 to 999 are all taken, the save fails with a clear message. A name can repeat (two clients called Protea get PRO001 and PRO002). A code can't repeat.
- **Renaming.** Renaming a client keeps its code.
- **Delete.** Out of scope, because the spec doesn't ask for it. Unlinking removes only the link row.

## 3. Definition of done

- **SQL Server schema.** [`database/schema.sql`](../database/schema.sql) can be re-run safely.
  - `Clients`: `ClientId` is the primary key. `Name` is `NVARCHAR NOT NULL`. `ClientCode` is `CHAR(6)`, with a unique constraint (`UQ_Clients_ClientCode`) and a check constraint for the `[A-Z]{3}[0-9]{3}` format.
  - `Contacts`: `ContactId` is the primary key. `Name`, `Surname` and `Email` are all `NVARCHAR NOT NULL`. `Email` is unique across all contacts (`UQ_Contacts_Email`).
  - `ClientContacts`: a many-to-many link table with a composite primary key `(ClientId, ContactId)` and foreign keys to both tables.
  - Indexes: `ClientContacts(ContactId)` for lookups from the contact's side, `Clients(Name)` and `Contacts(Surname, Name)` for sorting.
- **Validation and business logic (OOP, MVC).**
  - View models enforce `[Required]`, `[StringLength]` and an email pattern on the server, whatever the browser does. The same attributes drive the browser's validation.
  - A dedicated generator builds client codes, and the service retries if two saves collide on the same code.
  - Controllers stay thin. Rules live in services, and SQL lives in repositories.
- **AJAX and user feedback.**
  - Lists, tabs, saves, links and unlinks all use AJAX and return standard status codes: 200, 204, 400 (with errors per field), 404 and 500.
  - Errors from C# appear next to the field they belong to.
- **Tidiness.** Naming is consistent: PascalCase in C# and SQL, camelCase in JavaScript. There's no dead code, and there are no secrets in the repository.
