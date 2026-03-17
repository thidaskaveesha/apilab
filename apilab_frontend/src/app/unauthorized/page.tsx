"use client";
import Link from 'next/link';

export default function UnauthorizedPage() {
    const logout = () => {
        localStorage.clear();
    }

    return (
        <div style={{
            display: 'flex',
            flexDirection: 'column',
            alignItems: 'center',
            justifyContent: 'center',
            minHeight: '100vh',
            backgroundColor: '#f3f4f6',
            fontFamily: 'var(--font-google-sans)',
            width: '100vw'
        }}>
            <div style={{
                backgroundColor: 'white',
                padding: '3rem',
                borderRadius: '0.75rem',
                boxShadow: '0 10px 15px -3px rgba(0, 0, 0, 0.1), 0 4px 6px -2px rgba(0, 0, 0, 0.05)',
                textAlign: 'center',
                maxWidth: '100vw',
                width: '90%'
            }}>
                <h1 style={{ fontSize: '1.5rem', fontWeight: 'bold', color: '#dc2626', marginBottom: '1rem' }}>
                    Access Denied
                </h1>
                <p style={{ color: '#4b5563', marginBottom: '1.5rem' }}>
                    You do not have permission to view this page. Please log in with appropriate privileges.
                </p>
                <Link href="/" style={{
                    display: 'inline-block',
                    backgroundColor: '#2563eb',
                    color: 'white',
                    padding: '0.5rem 1rem',
                    boxShadow: '6px 6px 0 0 rgba(0, 0, 0, 1)',
                    textDecoration: 'none',
                    fontWeight: '500',
                    transition: 'background-color 0.2s'
                }}
                    onMouseEnter={(e) => e.currentTarget.style.backgroundColor = '#1d4ed8'}
                    onMouseLeave={(e) => e.currentTarget.style.backgroundColor = '#2563eb'}
                    onClick={logout}>
                    Return to Login
                </Link>
            </div>
        </div>
    );
}
