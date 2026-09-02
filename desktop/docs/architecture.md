# Desktop Architecture

`Views -> ViewModels -> IHospitalApi -> HttpClientFactory/AuthHeaderHandler -> Hospital.Api -> Application -> Repository/EF/Dapper/stored routines -> PostgreSQL`.

The composition root is `App.xaml.cs`. Views contain only UI event bridges (password input and dialog buttons). `ShellViewModel` owns navigation; `ResourceViewModel` owns paging and commands; `EntityEditorViewModel` reflects the existing `Hospital.Domain` contract to build typed forms. `TokenStore` is process-memory-only. `AuthHeaderHandler` adds bearer and correlation headers and raises the centralized unauthorized event.

The catalog is derived from the same domain entity assembly as the API registry, so route names and resource groups match the backend. Business rules remain authoritative in Application/Domain and PostgreSQL routines.
