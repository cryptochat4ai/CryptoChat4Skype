<p align="center"><img src="images/logo.png" width="110" alt="CryptoChat4Skype logo"></p>

# CryptoChat4Skype (2006–2016) — historic source code

> ⚠️ **Historic, NOT secure — do not use.** This repository is archived and kept for reference only.
> Its successor is **CryptoChat4AI** → https://cryptochat4.ai

CryptoChat4Skype was an add-on by **[SOFT & ARTS](https://www.softandarts.com)** (Luca Formica) that encrypted
Skype chats end-to-end, from 2006 to 2016. It was included in Skype's worldwide list of plug-ins.
Skype closed in 2025, and the encryption used here does not meet today's standards.

<p align="center"><img src="images/screenshot-2008.png" width="340" alt="CryptoChat 4 Skype 1.0.0.3 in 2008"><br>
<sub>CryptoChat 4 Skype 1.0.0.3 (2008): chats encrypted with RSA-1024, Skype Emoticons and Crypto Emoticons</sub></p>

<p align="center"><img src="CryptoEmoticons/0101.gif" width="40" alt=""> <img src="CryptoEmoticons/0102.gif" width="40" alt=""> <img src="CryptoEmoticons/0103.gif" width="40" alt=""> <img src="CryptoEmoticons/0104.gif" width="40" alt=""> <img src="CryptoEmoticons/0105.gif" width="40" alt=""> <img src="CryptoEmoticons/0106.gif" width="40" alt=""> <img src="CryptoEmoticons/0107.gif" width="40" alt=""> <img src="CryptoEmoticons/0108.gif" width="40" alt=""> <img src="CryptoEmoticons/0109.gif" width="40" alt=""> <img src="CryptoEmoticons/0110.gif" width="40" alt=""><br><sub>Crypto Emoticons: they travelled inside the encrypted text as codes (<code>*crypto1*</code> … <code>*crypto60*</code>), so Skype only saw ciphertext</sub></p>

## How it was described at the time

> "CryptoChat 4 Skype application that allows users to have secure, encrypted conversations over the Skype network.
> CryptoChat 4 Skype uses an encryption mechanisms based on the generation and distribution of 1024 bit asymetric RSA
> keys so that your chats are kept completely confidential between you and your […]
> CryptoChat is extremely simple to use. Just install it, select the contact you want to have secure chats with,
> generate a unique key and send it to your Crypto/Skype counterpart using Crypto's convenient Web sever stream
> mechanism. Once two Crypto users have succesfully exchanged encryption keys, they can immediately start chatting
> securely and privately"

(from the description published at the time on software download sites; in Italy it was listed by
[HTML.it](https://download.html.it/software/cryptochat-4-skype/))

## Why it is NOT secure (stated plainly)

- **RSA-1024 with PKCS#1 v1.5 applied directly to the text**, in blocks: no hybrid encryption, no authentication.
- **Key escrow inside every message:** each encrypted message also carried the conversation key pair, encrypted with
  keys built into the program. Although the executable was obfuscated, anyone able to decompile it could have read
  every message.
- **Keys and passwords hard-coded** in the source. In this public copy they have been replaced with
  `<REMOVED: …>` placeholders, together with web-service credentials, codes and email addresses.

## Its successor: CryptoChat4AI

[CryptoChat4AI](https://cryptochat4.ai) was designed from scratch to avoid all of this: keys generated and kept on
the user's devices, no copies of keys in messages.

- 🛡️ **Classical + Post-Quantum hybrid encryption:** [P-384](https://en.wikipedia.org/wiki/P-384) +
  [ML-KEM-1024](https://en.wikipedia.org/wiki/ML-KEM) (NIST standards, highest level), the level the
  [NSA](https://en.wikipedia.org/wiki/Commercial_National_Security_Algorithm_Suite) requires for government systems.
- 🎭 **Masking for Artificial Intelligences:** local models
  [Rizzo-PII](https://github.com/Rizzo-AI-Academy/rizzo-pii) + control decision model (trained with
  [Rizzo-Flow](https://github.com/Rizzo-AI-Academy/rizzo-flow) as its teacher) hide names and personal data on the
  device before the text reaches the AI ([how we measure it](https://cryptochat4.ai/come-misuriamo?lang=en)).

## What is in here

- VB.NET source (Visual Studio 2005–2010 project, .NET Framework), files converted to UTF-8.
- `CryptoEmoticons/`: the animated "Crypto Emoticons" shipped with the program (author and license of the original
  artwork unknown; included as historical material, not covered by the MIT license).

It **does not build as is**: it needs the `LFCrypto` and `LFWebServicesDLL` libraries (separate projects, not
published) and the Skype4COM API, which no longer exists. Signing keys, binaries and installers are not included.

## Licence

Source code: MIT (see `LICENSE`). Names and logos "CryptoChat4Skype" and "CryptoChat4AI" are not covered by the
licence. Skype is a trademark of Microsoft.

---

## In italiano

> ⚠️ **Storico, NON sicuro: non usarlo.** Questo repository è archiviato e serve solo per consultazione.
> Il successore è **CryptoChat4AI** → https://cryptochat4.ai

CryptoChat4Skype era un componente aggiuntivo di **[SOFT & ARTS](https://www.softandarts.com)** (Luca Formica) che
cifrava end-to-end le chat di Skype, dal 2006 al 2016. È stato incluso nella lista mondiale dei plug-in di Skype.
Skype ha chiuso nel 2025, e la cifratura usata qui non è all'altezza degli standard di oggi.

### Come veniva descritto all'epoca

La citazione in inglese è qui sopra: è la descrizione pubblicata all'epoca sui siti di download di programmi.
La scheda di [HTML.it](https://download.html.it/software/cryptochat-4-skype/) lo descriveva così:

> «CryptoChat 4 Skype è un plugin gratuito che permette di effettuare chat in modo del tutto privato attraverso il
> famoso programma VoIP. Il software usa una algoritmo RSA a 1024 bit per cifrare le comunicazioni tra due utenti.»

### Perché NON è sicuro (detto chiaramente)

- **RSA-1024 con PKCS#1 v1.5 applicato direttamente al testo**, a blocchi: niente cifratura ibrida, niente
  autenticazione.
- **Copia delle chiavi dentro ogni messaggio:** ogni messaggio cifrato conteneva anche la coppia di chiavi della
  conversazione, a sua volta cifrata con chiavi incorporate nel software. Sebbene l'eseguibile fosse offuscato,
  chiunque fosse stato in grado di decompilarlo avrebbe potuto leggere ogni messaggio.
- **Chiavi e password scritte nel codice.** In questa copia pubblica sono state sostituite da `<REMOVED: …>`, insieme
  alle credenziali dei web service, ai codici e agli indirizzi email.

### Il successore: CryptoChat4AI

[CryptoChat4AI](https://cryptochat4.ai) è stato progettato da zero per evitare tutto questo: chiavi generate e tenute
sui dispositivi dell'utente, nessuna copia delle chiavi nei messaggi.

- 🛡️ **Cifratura ibrida Classica + Post-Quantistica:** [P-384](https://en.wikipedia.org/wiki/P-384) +
  [ML-KEM-1024](https://it.wikipedia.org/wiki/Kyber) (standard NIST, livello massimo), il livello richiesto
  dall'[NSA](https://en.wikipedia.org/wiki/Commercial_National_Security_Algorithm_Suite) per i sistemi governativi.
- 🎭 **Mascheramento per Intelligenze Artificiali:** modelli locali
  [Rizzo-PII](https://github.com/Rizzo-AI-Academy/rizzo-pii) + modello decisionale di controllo (addestrato con
  [Rizzo-Flow](https://github.com/Rizzo-AI-Academy/rizzo-flow) come insegnante) nascondono nomi e dati personali sul
  dispositivo, prima che il testo arrivi all'AI ([come lo misuriamo](https://cryptochat4.ai/come-misuriamo?lang=it)).

### Cosa contiene

- Il sorgente VB.NET (progetto Visual Studio 2005–2010, .NET Framework), con i file convertiti in UTF-8.
- `CryptoEmoticons/`: le "Crypto Emoticons" animate distribuite con il programma (autore e licenza dei disegni
  originali sconosciuti; incluse come materiale storico, non coperte dalla licenza MIT).

**Così com'è non si compila:** servono le librerie `LFCrypto` e `LFWebServicesDLL` (progetti separati, non
pubblicati) e l'API Skype4COM, che non esiste più. Chiavi di firma, eseguibili e installatori non sono inclusi.

### Licenza

Codice sorgente: MIT (vedi `LICENSE`). I nomi e i loghi "CryptoChat4Skype" e "CryptoChat4AI" non sono coperti dalla
licenza. Skype è un marchio di Microsoft.
