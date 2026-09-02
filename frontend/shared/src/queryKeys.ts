export const queryKeys = {
  resources: { all: ['resources'] as const, list: (route:string, params:unknown) => ['resources', route, 'list', params] as const, detail: (route:string,id:string) => ['resources',route,'detail',id] as const },
  dashboard: ['dashboard'] as const,
  profile: ['auth','profile'] as const,
};
