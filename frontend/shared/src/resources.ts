import type { ResourceDefinition } from './types';

const catalog: Record<string, string[]> = {
  Admissions: ['admissions','beds','bed-assignments','discharges','operating-rooms','rooms','wards','ward-transfers'],
  Appointments: ['appointments','appointment-status-histories','appointment-types','doctor-schedules','employee-shifts','schedule-slots','waiting-queues'],
  Billing: ['insurance-claims','insurance-claim-items','insurance-providers','invoices','invoice-items','patient-insurances','payments','payment-methods','service-prices'],
  Clinical: ['clinical-notes','clinical-procedures','diagnosis-codes','diagnosises','encounters','medical-records','procedure-codes','surgeries','surgery-schedules','surgery-team-members','treatment-plans','treatment-plan-items','vital-signs'],
  Employees: ['doctors','employees','employee-addresses','nurses','pharmacists','receptionists','staff-departments','technicians'],
  Inventory: ['inventory-transactions','medical-supplies','purchase-orders','purchase-order-items','suppliers'],
  Laboratory: ['lab-orders','lab-order-items','lab-reference-ranges','lab-results','lab-samples','lab-tests'],
  Patients: ['patients','emergency-contacts','patient-addresses','patient-allergies','patient-identifiers','patient-medical-histories'],
  Pharmacy: ['drug-interactions','drug-inventories','drug-manufacturers','medications','medication-categories','pharmacy-stock-transactions','prescriptions','prescription-items'],
  Radiology: ['imaging-orders','imaging-results','imaging-types'],
  System: ['audit-logs','branches','departments','hospital-sites','medical-specialties','notifications','notification-templates','system-settings'],
};
const title = (route: string) => route.split('-').map(x => x[0].toUpperCase() + x.slice(1)).join(' ');
const patientRoutes = new Set(['appointments','departments','diagnosises','doctors','insurance-providers','invoices','lab-results','medical-records','notifications','patient-insurances','patients','payments','prescriptions']);
export const resources: ResourceDefinition[] = Object.entries(catalog).flatMap(([group, routes]) => routes.map(route => ({ entity: title(route), route, group, audience: patientRoutes.has(route) ? 'both' : 'admin' })));
export const resourceByRoute = (route?: string) => resources.find(x => x.route === route);
export const resourceGroups = Object.keys(catalog);
