# Major relationships

```mermaid
erDiagram
 HOSPITAL_SITE ||--o{ BRANCH : contains
 BRANCH ||--o{ DEPARTMENT : contains
 DEPARTMENT ||--o{ DOCTOR : employs
 DEPARTMENT ||--o{ WARD : contains
 WARD ||--o{ BED : contains
 PATIENT ||--o{ APPOINTMENT : books
 DOCTOR ||--o{ APPOINTMENT : attends
 PATIENT ||--o{ ADMISSION : has
 BED ||--o{ ADMISSION : assigned
 PATIENT ||--o{ PRESCRIPTION : receives
 PRESCRIPTION ||--|{ PRESCRIPTION_ITEM : contains
 MEDICATION ||--o{ PRESCRIPTION_ITEM : prescribed
 PATIENT ||--o{ LAB_ORDER : receives
 LAB_ORDER ||--o{ LAB_ORDER_ITEM : contains
 PATIENT ||--o{ INVOICE : billed
 INVOICE ||--|{ INVOICE_ITEM : contains
 INVOICE ||--o{ PAYMENT : settled_by
 MEDICATION ||--o{ DRUG_INVENTORY : stocked
```
