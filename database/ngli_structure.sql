-- NGLI Organogram Database Schema
-- Lightweight structure for 3D visualization

CREATE TABLE IF NOT EXISTS Companies (
    ID INTEGER PRIMARY KEY AUTOINCREMENT,
    Name TEXT NOT NULL,
    ShortName TEXT,
    Type TEXT NOT NULL, -- 'Root', 'Division', 'Company'
    Category TEXT, -- 'Core', 'Service', 'Financial', 'Support'
    ParentID INTEGER,
    Description TEXT,
    ColorHex TEXT, -- For bubble color
    FOREIGN KEY (ParentID) REFERENCES Companies(ID)
);

-- Root: NGLI
INSERT INTO Companies (Name, ShortName, Type, Category, ParentID, Description, ColorHex) VALUES
('Next Generational Leap Industries', 'NGLI', 'Root', NULL, NULL, 'Strategic Holding Company - Corporate Governance, Capital Allocation, and Strategic Oversight', '#FFD700');

-- Core Industrial Division (Parent for grouping)
INSERT INTO Companies (Name, ShortName, Type, Category, ParentID, Description, ColorHex) VALUES
('Core Industrial Division', 'Core', 'Division', 'Core', 1, 'Energy, Manufacturing, Agriculture, Infrastructure', '#FF6B35');

-- Core Industrial Companies
INSERT INTO Companies (Name, ShortName, Type, Category, ParentID, Description, ColorHex) VALUES
('AfriVolt Systems', 'AfriVolt', 'Company', 'Core', 2, 'Energy Security and Sustainable Power Generation. Renewable assets, battery storage, ethanol production, grid distribution', '#FFA500'),
('Titan Assembly & Fabrication', 'Titan Mfg', 'Company', 'Core', 2, 'Contract Manufacturing (ODM). Mass production of tractors, furniture, ethanol appliances, S3-FOPS solar slabs', '#FF4500'),
('Verde Harvest Corp', 'Verde', 'Company', 'Core', 2, 'Food Security and Industrial Feedstock. Land management, equipment leasing, value-added processing, bio-waste supply', '#32CD32'),
('Apex Engineering & Construction', 'Apex', 'Company', 'Core', 2, 'Rapid Urbanization and PPP. Affordable housing, infrastructure-for-tax model, pre-fabrication construction', '#4682B4');

-- Service & Technology Division
INSERT INTO Companies (Name, ShortName, Type, Category, ParentID, Description, ColorHex) VALUES
('Service & Technology Division', 'Service', 'Division', 'Service', 1, 'Telecommunications, Healthcare, R&D', '#9B59B6');

INSERT INTO Companies (Name, ShortName, Type, Category, ParentID, Description, ColorHex) VALUES
('Nexus Connectivity', 'Nexus', 'Company', 'Service', 7, 'Digital Infrastructure. Smart mesh network, fiber optics, ISP operations, E-Band radio systems', '#1E90FF'),
('Vitalis Health', 'Vitalis', 'Company', 'Service', 7, 'Accessible Medical Care. Modular hospitals, internal supply chain, medical equipment manufacturing', '#DC143C'),
('NGLI Institute for R&D', 'R&D Institute', 'Company', 'Service', 7, 'Intellectual Property and Human Capital. Centralized innovation, knowledge transfer, prototype development', '#8A2BE2');

-- Financial & Legal Division
INSERT INTO Companies (Name, ShortName, Type, Category, ParentID, Description, ColorHex) VALUES
('Financial & Legal Division', 'Financial', 'Division', 'Financial', 1, 'Treasury, Investment, Legal Services', '#DAA520');

INSERT INTO Companies (Name, ShortName, Type, Category, ParentID, Description, ColorHex) VALUES
('Treasury & Investment Office', 'Private Bank', 'Company', 'Financial', 11, 'Wealth Preservation. Asset backing (gold, silicon), internal capital market, captive insurance', '#FFD700'),
('Professional Services Group', 'Legal & Audit', 'Company', 'Financial', 11, 'Compliance and Risk Management. Internal governance, external consulting, auditing services', '#696969');

-- Support & Security Division
INSERT INTO Companies (Name, ShortName, Type, Category, ParentID, Description, ColorHex) VALUES
('Support & Security Division', 'Support', 'Division', 'Support', 1, 'Security, Logistics, Procurement, Real Estate, IT, Marketing', '#2E8B57');

INSERT INTO Companies (Name, ShortName, Type, Category, ParentID, Description, ColorHex) VALUES
('Aegis Defense & Risk Management', 'Aegis', 'Company', 'Support', 14, 'Physical Protection and Commercial Intelligence. Asset protection, transit security, reconnaissance, risk assessment', '#8B0000'),
('Velocity Logistics Network', 'Velocity', 'Company', 'Support', 14, 'Supply Chain Management. Fleet management, cold chain solutions, freight services', '#FF8C00'),
('Vanguard Global Procurement', 'Vanguard', 'Company', 'Support', 14, 'Global Sourcing and Trading. Bulk aggregation, arbitrage, resource acquisition', '#4169E1'),
('Estate One Management', 'Estate One', 'Company', 'Support', 14, 'Real Estate and Facility Management. Property management, land banking, facility maintenance', '#8B4513'),
('Synapse Systems', 'Synapse', 'Company', 'Support', 14, 'Digital Services and Cybersecurity. Internal software, cyber-defense, data centers, data sovereignty', '#00CED1'),
('Echo Brandworks', 'Echo', 'Company', 'Support', 14, 'Marketing and Media. In-house advertising, public relations, brand management', '#FF1493');

-- View for easy querying
CREATE VIEW IF NOT EXISTS CompanyHierarchy AS
SELECT 
    c.ID,
    c.Name,
    c.ShortName,
    c.Type,
    c.Category,
    c.ParentID,
    p.Name AS ParentName,
    c.Description,
    c.ColorHex
FROM Companies c
LEFT JOIN Companies p ON c.ParentID = p.ID;
