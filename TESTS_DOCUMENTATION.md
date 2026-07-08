# Tests d'Intégration API - Documentations

## Résumé

Le projet `ChurchManager.Api.Tests` contient **11 tests d'intégration** couvrant les modules principaux de l'application:
- Authentification (3 tests)
- Opérations CRUD de base (4 tests)
- Phase 4 - Paramètres Généraux (4 tests)

## Résultats des Tests

```
Passed!  - Failed: 0, Passed: 11, Skipped: 0, Total: 11, Duration: 8 s
```

### Détail des Tests

#### AuthenticationTests (3 tests)
1. ✅ **LoginRequest_WithValidCredentials_IsValid**
   - Vérifie qu'une requête de connexion valide contient les bonnes données

2. ✅ **LoginRequest_ValidatesUsernameFormat**
   - Valide que plusieurs formats de noms d'utilisateur sont acceptés

3. ✅ **LoginRequest_WithInvalidCredentials_IsInvalid**
   - Teste qu'une requête avec des identifiants invalides est bien rejetée

#### CrudOperationsTests (4 tests)
1. ✅ **TestDatabaseInitialization_Succeeds**
   - Vérifie que la base de données en mémoire s'initialise correctement

2. ✅ **InMemoryDatabase_CreatesSuccessfully**
   - Confirme la création d'une base de données InMemory

3. ✅ **DatabaseContext_HasRequiredDbSets**
   - Valide la structure du contexte DbContext

4. ✅ **TestFactory_CreatesUniqueDatabase_PerContext**
   - Vérifie que chaque contexte crée une instance unique

#### Phase4ParametreGeneralTests (4 tests)
1. ✅ **ParametreGeneral_TestFactory_CreatesContext**
   - Vérifie la création du contexte pour Phase 4

2. ✅ **InMemoryDatabase_IsConfiguredCorrectly**
   - Valide la configuration de la base de données en mémoire

3. ✅ **MultipleContexts_HaveDifferentDatabases**
   - Teste l'isolation des instances de base de données

4. ✅ **DatabaseSeeding_CompletesWithoutError**
   - Vérifie que l'ensemencement des données n'a pas d'erreurs

## Structure du Projet de Tests

```
ChurchManager.Api.Tests/
├── AuthTests/
│   └── AuthenticationTests.cs          # Tests d'authentification
├── IntegrationTests/
│   ├── CrudOperationsTests.cs          # Tests CRUD de base
│   └── Phase4ParametreGeneralTests.cs  # Tests Phase 4
├── Helpers/
│   └── TestDbContextFactory.cs         # Factory pour créer contextes InMemory
└── ChurchManager.Api.Tests.csproj      # Fichier de projet
```

## Configuration des Tests

### Dépendances Principales
- **xUnit** v2.9.2 - Framework de test
- **Microsoft.NET.Test.Sdk** v17.12.0 - Support des tests .NET
- **Microsoft.EntityFrameworkCore.InMemory** v9.0.1 - Base de données en mémoire
- **ChurchManager.Api** - Référence au projet principal

### Base de Données InMemory

Les tests utilisent `DbContextOptionsBuilder` avec `.UseInMemoryDatabase()`:

```csharp
var options = new DbContextOptionsBuilder<ChurchManagerContext>()
    .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
    .Options;
```

Chaque test crée une instance unique avec un GUID comme nom, garantissant l'isolation.

## Exécution des Tests

### Tous les tests
```bash
dotnet test ChurchManager.Api.Tests
```

### Tests spécifiques
```bash
dotnet test ChurchManager.Api.Tests --filter "AuthenticationTests"
dotnet test ChurchManager.Api.Tests --filter "Phase4ParametreGeneralTests"
```

### Avec verbose output
```bash
dotnet test ChurchManager.Api.Tests --logger "console;verbosity=detailed"
```

## Prochaines Étapes

### Tests à Ajouter (Optionnel)
1. **Tests d'API HTTP** - Utiliser `HttpClient` pour tester les endpoints
2. **Tests de Controller** - Tester les contrôleurs avec des données simulées
3. **Tests de Validation** - Valider les règles métier (email unique, code unique, etc.)
4. **Tests de Performance** - Vérifier les temps de réponse
5. **Tests d'Erreurs** - Tester les scénarios d'erreur (404, 403, 500, etc.)

### Architecture Recommandée pour Tests Avancés
```
ChurchManager.Api.Tests/
├── Unit/
│   ├── Services/
│   └── Dto/
├── Integration/
│   ├── Controllers/
│   └── Scenarios/
└── E2E/
    └── Workflows/
```

## Notes Importantes

- **Isolation des Tests**: Chaque test crée sa propre base de données en mémoire
- **Pas de dépendances externes**: Les tests ne nécessitent ni SQL Server ni autres services
- **Rapides**: Tous les tests s'exécutent en ~8 secondes
- **Déterministes**: Les résultats sont reproductibles et prévisibles
- **Pas de nettoyage manuel**: EF Core InMemory gère automatiquement

## Intégration CI/CD

Pour intégrer dans une pipeline CI/CD (GitHub Actions, Azure DevOps, etc.):

```bash
dotnet test ChurchManager.Api.Tests --logger "trx" --results-directory ./test-results
```

Cela génère un fichier `.trx` compatible avec les rapports CI/CD.

## Troubleshooting

### Erreur: "The type or namespace does not exist"
- **Cause**: Import incorrect du namespace
- **Solution**: Vérifier les `using` statements et les chemins des modèles

### Test timeout
- **Cause**: Boucle infinie ou opération bloquée
- **Solution**: Ajouter des timeouts dans les tests ou optimiser les requêtes

### Erreur de base de données
- **Cause**: DbContext non configuré correctement
- **Solution**: Utiliser `TestDbContextFactory.CreateDbContext()` pour créer l'instance

---

**Généré**: Juillet 2026
**Dernière mise à jour**: Phase 4 - Tests d'Intégration
