export const runtimeConfig = {
  apiBaseUrl: import.meta.env.VITE_API_BASE_URL || `${import.meta.env.VITE_BFF_BASE_URL || ''}/bff/api/`,
  bffBaseUrl: import.meta.env.VITE_BFF_BASE_URL || '',
  identityServerUrl: import.meta.env.VITE_IDENTITY_SERVER_URL || 'https://localhost:7001',
  clientId: import.meta.env.VITE_CLIENT_ID || 'hospital-bff',
  redirectUri: import.meta.env.VITE_REDIRECT_URI || window.location.origin,
};
