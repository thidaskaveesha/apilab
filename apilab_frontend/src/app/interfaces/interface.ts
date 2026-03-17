export interface ChildParameter {
  id?: number;
  name: string;
  type: string;
  isRequired: boolean;
}

export interface Parameter {
  id?: number;
  name: string;
  type: string;
  isRequired: boolean;
  childParameters: ChildParameter[];
}

export interface ApiFormData {
  id?: number;
  title: string;
  resource: string;
  method: string;
  apiKey: string;
  parameterGroupId?: number;
  parameters: Parameter[];
}

// Reusing ApiFormData structure since ApiDetails is essentially the same
export interface ApiDetails extends ApiFormData {}

export interface ApiModel {
  id: number;
  title: string;
  resource: string;
  method: string;
  apiKey: string;
  parameterGroupId?: number;
}
