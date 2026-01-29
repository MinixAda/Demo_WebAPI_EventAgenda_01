# Event Agenda

``
## Détail du projet
Backend  `Asp.net API`
Frontend  `Client React`
DB : `MS SQL Server`

## Architecture logicielle

Pattern `Clean architecture`

### Domain
Les éléments nécessaires au projet
- Models + validations
- Exceptions
- Enum
- ...

### ApplicationCore
- Traitement des `Use case`  du projet
- Implémentations des règles métiers sous forme de services
- Définition des dépendances en interfaces

### Presentation
Les projets qui sont utilisables par l'utilisateur
Exemple de projet : 
- WebAPI *
- App Console
- App desktop en WPF
- ...

### Infrastructures
Les projets qui permettent d'accéder aux ressources externes
Exemple d'accès : 
- DB *
- Mail *
- Web API externe
- ...

