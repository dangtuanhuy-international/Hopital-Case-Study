import { alpha, createTheme, type PaletteMode } from '@mui/material/styles';

export const createHospitalTheme = (mode: PaletteMode) => createTheme({
  palette: { mode, primary: { main: mode === 'light' ? '#006B73' : '#4FD8DF' }, secondary: { main: '#536DFE' }, success: { main: '#15803D' }, warning: { main: '#B45309' }, error: { main: '#B42318' }, background: { default: mode === 'light' ? '#F4F7F9' : '#0C1418', paper: mode === 'light' ? '#FFFFFF' : '#142127' } },
  shape: { borderRadius: 12 },
  spacing: 8,
  typography: { fontFamily: 'Inter, Segoe UI, sans-serif', h1: { fontSize: '2rem', fontWeight: 750 }, h2: { fontSize: '1.5rem', fontWeight: 700 }, h3: { fontSize: '1.15rem', fontWeight: 700 }, button: { textTransform: 'none', fontWeight: 650 } },
  components: {
    MuiButton: { defaultProps: { disableElevation: true }, styleOverrides: { root: { borderRadius: 10 } } },
    MuiCard: { styleOverrides: { root: ({ theme }) => ({ border: `1px solid ${alpha(theme.palette.divider, .7)}`, boxShadow: '0 8px 28px rgba(15,23,42,.06)' }) } },
    MuiPaper: { styleOverrides: { rounded: { borderRadius: 14 } } },
    MuiTextField: { defaultProps: { size: 'small' } },
    MuiAlert: { styleOverrides: { root: { borderRadius: 10 } } },
  },
});
